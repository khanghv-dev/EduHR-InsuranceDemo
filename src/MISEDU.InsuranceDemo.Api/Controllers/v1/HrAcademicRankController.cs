using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.AcademicRanks;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Quản lý danh mục Học hàm (hrAcademicRank).
/// </summary>
[ApiController]
[Route("v1/hrm/HrAcademicRank")]
[Tags("4. Danh mục Học hàm")]
[Produces("application/json")]
public sealed class HrAcademicRankController : ControllerBase
{
    private readonly ISender _sender;

    public HrAcademicRankController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy danh sách Học hàm (lọc theo keyword và trạng thái isActived: 1, 2 hoặc tất cả).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CatalogItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<CatalogItemDto>>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? isActived,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAcademicRanksQuery(keyword, isActived), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xem chi tiết một Học hàm theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<CatalogItemDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAcademicRankByIdQuery(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Tạo mới Học hàm (mặc định isActived = 1).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<CatalogItemDto>>> Create(
        [FromBody] CreateCatalogItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateAcademicRankCommand(request.Code, request.Name, request.Description),
            cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Cập nhật thông tin Học hàm theo ID.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<CatalogItemDto>>> Update(
        int id,
        [FromBody] UpdateCatalogItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateAcademicRankCommand(id, request.Code, request.Name, request.Description),
            cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xóa mềm Học hàm (chuyển isActived = 2).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<bool>>> SoftDelete(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteAcademicRankCommand(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
