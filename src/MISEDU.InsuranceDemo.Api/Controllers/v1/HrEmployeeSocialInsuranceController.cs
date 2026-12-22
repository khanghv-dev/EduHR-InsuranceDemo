using MediatR;
using Microsoft.AspNetCore.Mvc;
using MISEDU.InsuranceDemo.Application.Features.SocialInsurances;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;

namespace MISEDU.InsuranceDemo.Api.Controllers.v1;

/// <summary>
/// Quản lý quá trình tham gia Bảo hiểm xã hội (BHXH) của nhân sự.
/// </summary>
[ApiController]
[Route("v1/hrm/HrEmployeeSocialInsurance")]
[Tags("1. Quá trình Bảo hiểm xã hội (BHXH)")]
[Produces("application/json")]
public sealed class HrEmployeeSocialInsuranceController : ControllerBase
{
    private readonly ISender _sender;

    public HrEmployeeSocialInsuranceController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lấy danh sách quá trình đóng BHXH (hỗ trợ lọc theo từ khóa, trạng thái isActived 1/2 và employeeID).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<InsuranceRecordDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<InsuranceRecordDto>>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? isActived,
        [FromQuery] int? employeeID,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSocialInsurancesQuery(keyword, isActived, employeeID), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Xem chi tiết một quá trình đóng BHXH theo ID (kèm thông tin nhân sự và mức đóng tự động tính).
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<InsuranceRecordDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<InsuranceRecordDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSocialInsuranceByIdQuery(id), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Tạo mới quá trình đóng BHXH (kiểm tra trùng giai đoạn, upload minh chứng Base64 và tự tính mức đóng 8% - 17.5%).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<InsuranceRecordDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<InsuranceRecordDto>>> Create(
        [FromBody] CreateInsuranceRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateSocialInsuranceCommand(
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
    /// Cập nhật quá trình đóng BHXH (loại trừ chính bản ghi khi kiểm tra trùng giai đoạn; giữ nguyên minh chứng cũ nếu không gửi Base64 mới).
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
        var command = new UpdateSocialInsuranceCommand(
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
    /// Xóa mềm quá trình đóng BHXH (chuyển isActived = 2, ghi nhận deletedAt &amp; deletedBy theo giờ VN, không xóa vật lý).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object?>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<bool>>> SoftDelete(
        int id,
        [FromQuery] int deletedBy = 6,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new DeleteSocialInsuranceCommand(id, deletedBy), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
