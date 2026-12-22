using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.Health;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

[ApiController]
[Route("api/v1/health")]
[Tags("7. Hệ thống (Health Check)")]
public sealed class HealthController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IWebHostEnvironment _environment;

    public HealthController(ISender sender, IWebHostEnvironment environment)
    {
        _sender = sender;
        _environment = environment;
    }

    /// <summary>
    /// Kiểm tra tình trạng hoạt động của Web API và MediatR Pipeline.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<HealthCheckDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<HealthCheckDto>>> GetHealth(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHealthQuery(_environment.EnvironmentName), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
