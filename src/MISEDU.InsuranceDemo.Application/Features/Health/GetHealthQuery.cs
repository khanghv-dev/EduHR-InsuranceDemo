using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Application.Features.Health;

/// <summary>
/// Truy vấn kiểm tra tình trạng sẵn sàng của tầng Application & MediatR pipeline.
/// </summary>
public sealed record GetHealthQuery(string EnvironmentName) : IQuery<HealthCheckDto>;

public sealed class GetHealthQueryHandler : IRequestHandler<GetHealthQuery, Result<HealthCheckDto>>
{
    public Task<Result<HealthCheckDto>> Handle(GetHealthQuery request, CancellationToken cancellationToken)
    {
        var dto = new HealthCheckDto(
            Service: "MISEDU.InsuranceDemo.Api",
            Status: "Healthy",
            Environment: request.EnvironmentName,
            TimestampUtc: DateTime.UtcNow);

        return Task.FromResult(Result<HealthCheckDto>.Success(dto));
    }
}
