using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.Dashboard;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Thống kê tổng quan Dashboard Quản lý Bảo hiểm xã hội &amp; Bảo hiểm y tế.
/// </summary>
[ApiController]
[Route("v1/hrm/Dashboard")]
[Tags("0. Dashboard Thống kê Bảo hiểm")]
[Produces("application/json")]
public sealed class DashboardController : ControllerBase
{
    private readonly ISender _sender;

    public DashboardController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy số liệu tổng hợp: tổng nhân sự, số quá trình BHXH/BHYT đang đóng, tổng quỹ đóng hàng tháng và 5 bản ghi cập nhật gần nhất.
    /// </summary>
    [HttpGet("Summary")]
    [ProducesResponseType(typeof(Result<DashboardSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<DashboardSummaryDto>>> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetDashboardSummaryQuery(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
