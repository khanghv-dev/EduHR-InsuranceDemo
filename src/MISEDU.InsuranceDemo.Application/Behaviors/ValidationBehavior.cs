using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Behaviors;

/// <summary>
/// MediatR Pipeline Behavior tự động kiểm tra tính hợp lệ của Request thông qua FluentValidation.
/// Nếu phát hiện lỗi, ném DomainValidationException kèm mã lỗi VALIDATION_ERROR và danh sách lỗi từng trường.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var rawFailures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (rawFailures.Count > 0)
        {
            var errorList = rawFailures
                .Select(failure => failure.ErrorMessage)
                .Distinct()
                .ToList();

            var fieldErrors = rawFailures
                .GroupBy(f => string.IsNullOrWhiteSpace(f.PropertyName) ? "general" : ToCamelCase(f.PropertyName))
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(f => f.ErrorMessage).Distinct().ToArray());

            throw new DomainValidationException(
                message: errorList[0],
                errors: errorList,
                errorCode: "VALIDATION_ERROR",
                fieldErrors: fieldErrors);
        }

        return await next();
    }

    private static string ToCamelCase(string name) =>
        string.IsNullOrEmpty(name) || char.IsLower(name[0])
            ? name
            : char.ToLowerInvariant(name[0]) + name[1..];
}
