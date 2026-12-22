using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.SalaryBenefitMethods;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Quản lý danh mục Hình thức hưởng lương (hrSalaryBenefitMethod).
/// </summary>
[ApiController]
[Route("v1/hrm/HrSalaryBenefitMethod")]
[Tags("3. Danh mục Hình thức hưởng lương")]
[Produces("application/json")]
public sealed class HrSalaryBenefitMethodController : ControllerBase
{
    private readonly ISender _sender;

    public HrSalaryBenefitMethodController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy danh sách Hình thức hưởng lương (lọc theo keyword và trạng thái isActived: 1, 2 hoặc tất cả).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CatalogItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<CatalogItemDto>>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? isActived,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSalaryBenefitMethodsQuery(keyword, isActived), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xem chi tiết một Hình thức hưởng lương theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<CatalogItemDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSalaryBenefitMethodByIdQuery(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Tạo mới Hình thức hưởng lương (mặc định isActived = 1).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<CatalogItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<CatalogItemDto>>> Create(
        [FromBody] CreateCatalogItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateSalaryBenefitMethodCommand(request.Code, request.Name, request.Description),
            cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Cập nhật thông tin Hình thức hưởng lương theo ID.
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
            new UpdateSalaryBenefitMethodCommand(id, request.Code, request.Name, request.Description),
            cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xóa mềm Hình thức hưởng lương (chuyển isActived = 2).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<bool>>> SoftDelete(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteSalaryBenefitMethodCommand(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
