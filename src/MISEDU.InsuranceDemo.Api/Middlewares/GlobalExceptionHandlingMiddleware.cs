using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Api.Middlewares;

/// <summary>
/// Middleware xử lý ngoại lệ tập trung toàn cục, chuẩn hóa phản hồi JSON khớp với cấu trúc Result.
/// - 400 Bad Request: Lỗi Validation hoặc quy tắc nghiệp vụ (kèm errorCode và fieldErrors).
/// - 404 Not Found: Không tìm thấy bản ghi hoặc bản ghi đã bị xóa mềm.
/// - 500 Internal Server Error: Các lỗi hệ thống ngoài dự kiến.
/// </summary>
public sealed class GlobalExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorCode, errorMessage, errors, fieldErrors) = exception switch
        {
            DomainValidationException domainValidationEx => (
                (int)HttpStatusCode.BadRequest,
                domainValidationEx.ErrorCode,
                domainValidationEx.Message,
                domainValidationEx.Errors,
                domainValidationEx.FieldErrors),

            ValidationException fluentValidationEx => (
                (int)HttpStatusCode.BadRequest,
                "VALIDATION_ERROR",
                "Dữ liệu đầu vào không hợp lệ.",
                (IReadOnlyList<string>)fluentValidationEx.Errors
                    .Select(e => e.ErrorMessage)
                    .Distinct()
                    .ToList(),
                (IReadOnlyDictionary<string, string[]>?)fluentValidationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray())),

            NotFoundException notFoundEx => (
                (int)HttpStatusCode.NotFound,
                notFoundEx.ErrorCode,
                notFoundEx.Message,
                (IReadOnlyList<string>)new[] { notFoundEx.Message },
                (IReadOnlyDictionary<string, string[]>?)null),

            KeyNotFoundException keyNotFoundEx => (
                (int)HttpStatusCode.NotFound,
                "NOT_FOUND",
                keyNotFoundEx.Message,
                (IReadOnlyList<string>)new[] { keyNotFoundEx.Message },
                (IReadOnlyDictionary<string, string[]>?)null),

            _ => (
                (int)HttpStatusCode.InternalServerError,
                "INTERNAL_SERVER_ERROR",
                "Đã xảy ra lỗi hệ thống không mong muốn. Vui lòng thử lại sau.",
                (IReadOnlyList<string>)new[] { "Internal Server Error" },
                (IReadOnlyDictionary<string, string[]>?)null)
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception occurred while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning("Handled business/validation exception ({StatusCode} - {ErrorCode}): {Message}",
                statusCode, errorCode, errorMessage);
        }

        var responsePayload = Result<object?>.Failure(
            errorMessage: errorMessage,
            statusCode: statusCode,
            errors: errors,
            errorCode: errorCode,
            fieldErrors: fieldErrors);

        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(responsePayload, JsonOptions);
        await context.Response.WriteAsync(json);
    }
}
