using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.ScientificTitles;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Quản lý danh mục Chức danh khoa học (hrScientificTitle).
/// </summary>
[ApiController]
[Route("v1/hrm/HrScientificTitle")]
[Tags("5. Danh mục Chức danh khoa học")]
[Produces("application/json")]
public sealed class HrScientificTitleController : ControllerBase
{
    private readonly ISender _sender;

    public HrScientificTitleController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy danh sách Chức danh khoa học (lọc theo keyword và trạng thái isActived: 1, 2 hoặc tất cả).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CatalogItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<CatalogItemDto>>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? isActived,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetScientificTitlesQuery(keyword, isActived), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xem chi tiết một Chức danh khoa học theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<CatalogItemDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetScientificTitleByIdQuery(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Tạo mới Chức danh khoa học (mặc định isActived = 1).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<CatalogItemDto>>> Create(
        [FromBody] CreateCatalogItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateScientificTitleCommand(request.Code, request.Name, request.Description),
            cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Cập nhật thông tin Chức danh khoa học theo ID.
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
            new UpdateScientificTitleCommand(id, request.Code, request.Name, request.Description),
            cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xóa mềm Chức danh khoa học (chuyển isActived = 2).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<bool>>> SoftDelete(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteScientificTitleCommand(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
