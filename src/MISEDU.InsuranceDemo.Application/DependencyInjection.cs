using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MISEDU.InsuranceDemo.Application.Behaviors;

namespace MISEDU.InsuranceDemo.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Đăng ký MediatR, FluentValidation và các Pipeline Behaviors của tầng Application.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
