using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.HealthInsurances;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Quản lý quá trình tham gia Bảo hiểm y tế (BHYT) của nhân sự.
/// </summary>
[ApiController]
[Route("v1/hrm/HrEmployeeHealthInsurance")]
[Tags("2. Quá trình Bảo hiểm y tế (BHYT)")]
[Produces("application/json")]
public sealed class HrEmployeeHealthInsuranceController : ControllerBase
{
    private readonly ISender _sender;

    public HrEmployeeHealthInsuranceController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy danh sách quá trình đóng BHYT (hỗ trợ lọc theo từ khóa, trạng thái isActived 1/2 và employeeID).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<InsuranceRecordDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<InsuranceRecordDto>>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? isActived,
        [FromQuery] int? employeeID,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHealthInsurancesQuery(keyword, isActived, employeeID), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xem chi tiết một quá trình đóng BHYT theo ID (kèm thông tin nhân sự và mức đóng tự động tính).
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<InsuranceRecordDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<InsuranceRecordDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHealthInsuranceByIdQuery(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Tạo mới quá trình đóng BHYT (kiểm tra trùng giai đoạn, upload minh chứng Base64 và tự tính mức đóng 1.5% - 3%).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<InsuranceRecordDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<InsuranceRecordDto>>> Create(
        [FromBody] CreateInsuranceRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateHealthInsuranceCommand(
            EmployeeId: request.EmployeeId,
            FromMonth: request.FromMonth,
            ToMonth: request.ToMonth,
            UnitName: request.UnitName,
            SalaryValue: request.SalaryValue,
            SalaryValueType: request.SalaryValueType,
            AllowanceValue: request.AllowanceValue,
            AllowanceValueType: request.AllowanceValueType,
            ProofFileName: request.ProofFileName,
            ProofFileBase64: request.ProofFileBase64,
            CreatedBy: request.CreatedBy > 0 ? request.CreatedBy : 6);

        var result = await _sender.Send(command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Cập nhật quá trình đóng BHYT (loại trừ chính bản ghi khi kiểm tra trùng giai đoạn; giữ nguyên minh chứng cũ nếu không gửi Base64 mới).
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Result<InsuranceRecordDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<InsuranceRecordDto>>> Update(
        int id,
        [FromBody] UpdateInsuranceRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateHealthInsuranceCommand(
            Id: id,
            EmployeeId: request.EmployeeId,
            FromMonth: request.FromMonth,
            ToMonth: request.ToMonth,
            UnitName: request.UnitName,
            SalaryValue: request.SalaryValue,
            SalaryValueType: request.SalaryValueType,
            AllowanceValue: request.AllowanceValue,
            AllowanceValueType: request.AllowanceValueType,
            ProofFileName: request.ProofFileName,
            ProofFileBase64: request.ProofFileBase64,
            UpdatedBy: request.UpdatedBy > 0 ? request.UpdatedBy : 6);

        var result = await _sender.Send(command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xóa mềm quá trình đóng BHYT (chuyển isActived = 2, ghi nhận deletedAt &amp; deletedBy theo giờ VN, không xóa vật lý).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<bool>>> SoftDelete(
        int id,
        [FromQuery] int deletedBy = 6,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new DeleteHealthInsuranceCommand(id, deletedBy), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
