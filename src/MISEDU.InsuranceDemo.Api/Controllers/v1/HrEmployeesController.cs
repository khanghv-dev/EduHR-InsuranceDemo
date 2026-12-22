using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.Employees;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Quản lý hồ sơ Nhân sự giả lập (hrEmployees) phục vụ dropdown chọn nhân sự và tra cứu.
/// </summary>
[ApiController]
[Route("v1/hrm/HrEmployees")]
[Tags("6. Hồ sơ Nhân sự (Giả lập)")]
[Produces("application/json")]
public sealed class HrEmployeesController : ControllerBase
{
    private readonly ISender _sender;

    public HrEmployeesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy danh sách hồ sơ Nhân sự (kèm tên Hình thức hưởng lương, Học hàm và Chức danh khoa học).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EmployeeDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EmployeeDto>>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? isActived,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmployeesQuery(keyword, isActived), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xem chi tiết một hồ sơ Nhân sự theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<EmployeeDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmployeeByIdQuery(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Tạo mới hồ sơ Nhân sự giả lập.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<EmployeeDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<EmployeeDto>>> Create(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeCommand(
            EmployeeCode: request.EmployeeCode,
            FullName: request.FullName,
            Gender: request.Gender,
            DateOfBirth: request.DateOfBirth,
            Email: request.Email,
            PhoneNumber: request.PhoneNumber,
            DepartmentName: request.DepartmentName,
            PositionName: request.PositionName,
            SalaryBenefitMethodId: request.SalaryBenefitMethodId,
            AcademicRankId: request.AcademicRankId,
            ScientificTitleId: request.ScientificTitleId);

        var result = await _sender.Send(command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Cập nhật thông tin hồ sơ Nhân sự theo ID.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Result<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<EmployeeDto>>> Update(
        int id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeCommand(
            Id: id,
            EmployeeCode: request.EmployeeCode,
            FullName: request.FullName,
            Gender: request.Gender,
            DateOfBirth: request.DateOfBirth,
            Email: request.Email,
            PhoneNumber: request.PhoneNumber,
            DepartmentName: request.DepartmentName,
            PositionName: request.PositionName,
            SalaryBenefitMethodId: request.SalaryBenefitMethodId,
            AcademicRankId: request.AcademicRankId,
            ScientificTitleId: request.ScientificTitleId);

        var result = await _sender.Send(command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xóa mềm hồ sơ Nhân sự (chuyển isActived = 2).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<bool>>> SoftDelete(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteEmployeeCommand(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
