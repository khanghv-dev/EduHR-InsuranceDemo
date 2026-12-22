using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using MISEDU.InsuranceDemo.Api.Middlewares;
using MISEDU.InsuranceDemo.Api.Services;
using MISEDU.InsuranceDemo.Application;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Persistence;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký DI từ tầng Application và Persistence
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration.GetConnectionString("DefaultConnection"));

// 2. Đăng ký dịch vụ hạ tầng tệp minh chứng tại tầng API
builder.Services.AddScoped<IFileService, FileService>();

// 3. Đăng ký Controllers (chuyển toàn bộ kiểm tra trường bắt buộc sang FluentValidation tiếng Việt)
builder.Services
    .AddControllers(options =>
    {
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var fieldErrors = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "Giá trị dữ liệu không đúng định dạng."
                            : e.ErrorMessage)
                        .ToArray());

            var errors = fieldErrors.Values.SelectMany(x => x).Distinct().ToList();
            var payload = Result<object?>.Failure(
                errorMessage: errors.FirstOrDefault() ?? "Dữ liệu JSON gửi lên không đúng định dạng.",
                statusCode: StatusCodes.Status400BadRequest,
                errors: errors,
                errorCode: "INVALID_REQUEST_FORMAT",
                fieldErrors: fieldErrors);

            return new BadRequestObjectResult(payload);
        };
    });

// 4. Cấu hình Swagger/OpenAPI hiển thị đầy đủ XML comments và phân nhóm theo Tags
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MISEDU Insurance Demo API",
        Version = "v1",
        Description = "Hệ thống API Quản lý Quá trình Bảo hiểm Xã hội (BHXH) & Bảo hiểm Y tế (BHYT) - Clean Architecture (.NET 8, CQRS MediatR, FluentValidation, SQL Server)."
    });

    var apiXmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(apiXmlPath))
    {
        options.IncludeXmlComments(apiXmlPath, includeControllerXmlComments: true);
    }

    var contractXmlPath = Path.Combine(AppContext.BaseDirectory, $"{typeof(InsuranceRecordDto).Assembly.GetName().Name}.xml");
    if (File.Exists(contractXmlPath))
    {
        options.IncludeXmlComments(contractXmlPath);
    }
});

var app = builder.Build();

// 5. Tự động tạo SQL Server Database & nạp dữ liệu giả lập sạch khi khởi chạy
using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();
    await dbInitializer.InitializeAsync();
}

// 6. Cấu hình Global Exception Handling Middleware
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// 7. Bật Swagger UI phục vụ kiểm thử API & chụp ảnh báo cáo
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MISEDU Insurance Demo API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "MISEDU Insurance Demo - Swagger UI";
});

// 8. Phục vụ giao diện Web tĩnh tại wwwroot/ (index.html & uploads)
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    // Tắt cache trình duyệt cho giao diện để luôn thấy bản mới nhất khi demo
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    }
});

app.UseAuthorization();
app.MapControllers();

app.Run();
