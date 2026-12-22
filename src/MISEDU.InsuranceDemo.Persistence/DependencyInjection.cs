using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Persistence.Repositories;

namespace MISEDU.InsuranceDemo.Persistence;

public static class DependencyInjection
{
    public const string DefaultSqlServerConnectionString =
        "Server=localhost\\SQLEXPRESS02;Database=MISEDU_InsuranceDemo;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    /// <summary>
    /// Đăng ký AppDbContext (SQL Server), GenericRepository, UnitOfWork và DbInitializer cho tầng Persistence.
    /// </summary>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        string? connectionString = null)
    {
        var resolvedConnectionString = string.IsNullOrWhiteSpace(connectionString)
            ? DefaultSqlServerConnectionString
            : connectionString;

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(resolvedConnectionString));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DbInitializer>();

        return services;
    }
}
