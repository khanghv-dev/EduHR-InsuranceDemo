using MISEDU.InsuranceDemo.Domain.Abstractions;

namespace MISEDU.InsuranceDemo.Domain.Entities;

/// <summary>
/// Quá trình tham gia Bảo hiểm xã hội - BHXH (ánh xạ bảng hrEmployeeSocialInsurance - đúng đủ 18 cột).
/// Cột 1 (Id -> socialInsuranceID) và Cột 12 (IsActived -> isActived) kế thừa từ BaseEntity.
/// </summary>
public class HrEmployeeSocialInsurance : BaseEntity, IAuditableEntity
{
    /// <summary>
    /// 2. employeeID: Khóa ngoại tham chiếu hrEmployees(employeeID).
    /// </summary>
    public int EmployeeId { get; set; }

    /// <summary>
    /// 3. fromMonth: Từ tháng (lưu ngày đầu tháng 00:00:00).
    /// </summary>
    public DateTime FromMonth { get; set; }

    /// <summary>
    /// 4. toMonth: Đến tháng (lưu ngày đầu tháng; NULL nghĩa là đang áp dụng).
    /// </summary>
    public DateTime? ToMonth { get; set; }

    /// <summary>
    /// 5. unitName: Đơn vị công tác / đóng BHXH (nhập text theo form).
    /// </summary>
    public string UnitName { get; set; } = string.Empty;

    /// <summary>
    /// 6. salaryValue: Giá trị tiền lương hoặc hệ số đóng BHXH.
    /// </summary>
    public decimal SalaryValue { get; set; }

    /// <summary>
    /// 7. salaryValueType: Loại giá trị tiền lương (1 = Số tiền, 2 = Hệ số).
    /// </summary>
    public int SalaryValueType { get; set; }

    /// <summary>
    /// 8. allowanceValue: Giá trị phụ cấp đóng BHXH (NULL nếu không nhập).
    /// </summary>
    public decimal? AllowanceValue { get; set; }

    /// <summary>
    /// 9. allowanceValueType: Loại giá trị phụ cấp (1 = Số tiền, 2 = Hệ số; NULL nếu không có phụ cấp).
    /// </summary>
    public int? AllowanceValueType { get; set; }

    /// <summary>
    /// 10. evidenceFileName: Tên tệp minh chứng để hiển thị.
    /// </summary>
    public string? EvidenceFileName { get; set; }

    /// <summary>
    /// 11. evidenceFilePath: Đường dẫn lưu tệp minh chứng sau khi upload.
    /// </summary>
    public string? EvidenceFilePath { get; set; }

    /// <summary>
    /// 13. createdBy: Người tạo bản ghi (employeeID).
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// 14. createdAt: Thời điểm tạo bản ghi (UTC+7).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 15. updatedBy: Người cập nhật gần nhất (employeeID).
    /// </summary>
    public int? UpdatedBy { get; set; }

    /// <summary>
    /// 16. updatedAt: Thời điểm cập nhật gần nhất (UTC+7).
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 17. deletedBy: Người thực hiện xóa mềm (employeeID).
    /// </summary>
    public int? DeletedBy { get; set; }

    /// <summary>
    /// 18. deletedAt: Thời điểm xóa mềm (UTC+7).
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    // Navigation property
    public HrEmployee? Employee { get; set; }
}
