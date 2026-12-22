using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Moq;
using MISEDU.InsuranceDemo.Application.Behaviors;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Tests;

public sealed class ResultTests
{
    [Fact]
    public void ResultGeneric_Success_ShouldSetExpectedProperties()
    {
        // Arrange
        var sampleDto = new HealthCheckDto(
            Service: "MISEDU.InsuranceDemo.Api",
            Status: "Healthy",
            Environment: "Test",
            TimestampUtc: new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc));

        // Act
        var result = Result<HealthCheckDto>.Success(sampleDto, statusCode: 200);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal("Healthy", result.Data.Status);
        Assert.Null(result.ErrorMessage);
        Assert.Null(result.Errors);
    }

    [Fact]
    public void ResultGeneric_Failure_ShouldSetErrorDetailsAndDefaultData()
    {
        // Arrange
        var errors = new List<string> { "Mã hồ sơ bảo hiểm không được để trống." };

        // Act
        var result = Result<string>.Failure(
            errorMessage: "Dữ liệu đầu vào không hợp lệ.",
            statusCode: 400,
            errors: errors);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.Null(result.Data);
        Assert.Equal("Dữ liệu đầu vào không hợp lệ.", result.ErrorMessage);
        Assert.NotNull(result.Errors);
        Assert.Single(result.Errors);
    }

    [Fact]
    public async Task ValidationBehavior_WhenValidatorFails_ShouldThrowDomainValidationException()
    {
        // Arrange
        var validatorMock = new Mock<IValidator<DummyCommand>>();
        validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DummyCommand>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[]
            {
                new ValidationFailure("Code", "Mã bảo hiểm không hợp lệ.")
            }));

        var behavior = new ValidationBehavior<DummyCommand, Result>(new[] { validatorMock.Object });
        RequestHandlerDelegate<Result> next = () => Task.FromResult(Result.Success());

        // Act & Assert
        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => behavior.Handle(new DummyCommand(""), next, CancellationToken.None));

        Assert.Contains("Mã bảo hiểm không hợp lệ.", ex.Errors);
    }

    public sealed record DummyCommand(string Code) : IRequest<Result>;
}
