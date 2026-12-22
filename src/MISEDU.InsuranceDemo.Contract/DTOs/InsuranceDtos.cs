namespace MISEDU.InsuranceDemo.Contract.DTOs;

/// <summary>
/// DTO phản hồi chi tiết quá trình tham gia BHXH hoặc BHYT kèm đầy đủ thông tin nhân sự và số liệu mức đóng tự động tính toán.
/// </summary>
public sealed class InsuranceRecordDto
{
    public int Id { get; init; }
    public string InsuranceType { get; init; } = string.Empty; // "BHXH" hoặc "BHYT"
    public int EmployeeId { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string EmployeeFullName { get; init; } = string.Empty;
    public string DepartmentName { get; init; } = string.Empty;
    public string PositionName { get; init; } = string.Empty;

    public DateTime FromMonth { get; init; }
    public DateTime? ToMonth { get; init; }
    public string PeriodDisplay { get; init; } = string.Empty;
    public string UnitName { get; init; } = string.Empty;

    // Giá trị gốc lưu trong DB (1 = Số tiền VNĐ, 2 = Hệ số lương cơ sở 2.340.000đ)
    public decimal SalaryValue { get; init; }
    public int SalaryValueType { get; init; }
    public decimal? AllowanceValue { get; init; }
    public int? AllowanceValueType { get; init; }

    // Minh chứng
    public string? EvidenceFileName { get; init; }
    public string? EvidenceFilePath { get; init; }
    public string? ProofFilePath => EvidenceFilePath;

    // Số liệu quy đổi VNĐ & mức đóng tự động tính toán
    public decimal SalaryAmount { get; init; }
    public decimal AllowanceAmount { get; init; }
    public decimal BaseSalary { get; init; }
    public int TotalMonths { get; init; }
    public decimal EmployeeContributionRate { get; init; }
    public decimal EmployerContributionRate { get; init; }
    public decimal EmployeeContribution { get; init; }
    public decimal EmployerContribution { get; init; }
    public decimal TotalMonthlyContribution { get; init; }
    public decimal TotalContributionAllMonths { get; init; }

    // Trạng thái & Truy vết (UTC+7)
    public int IsActived { get; init; }
    public int CreatedBy { get; init; }
    public DateTime CreatedAt { get; init; }
    public int? UpdatedBy { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public int? DeletedBy { get; init; }
    public DateTime? DeletedAt { get; init; }
}

/// <summary>
/// Request DTO tạo mới quá trình đóng BHXH / BHYT.
/// </summary>
public sealed class CreateInsuranceRequest
{
    public int EmployeeId { get; set; }
    public DateTime FromMonth { get; set; }
    public DateTime? ToMonth { get; set; }
    public string UnitName { get; set; } = string.Empty;

    /// <summary>
    /// Mức lương đóng bảo hiểm (số tiền VNĐ nếu SalaryValueType = 1, hoặc hệ số nếu SalaryValueType = 2).
    /// </summary>
    public decimal SalaryValue { get; set; }

    /// <summary>
    /// Loại giá trị tiền lương: 1 = Số tiền (VNĐ), 2 = Hệ số (quy đổi theo lương cơ sở 2.340.000đ). Mặc định = 1.
    /// </summary>
    public int SalaryValueType { get; set; } = 1;

    /// <summary>
    /// Phụ cấp đóng bảo hiểm (tùy chọn; bằng 0 hoặc null nếu không có phụ cấp).
    /// </summary>
    public decimal? AllowanceValue { get; set; }

    /// <summary>
    /// Loại giá trị phụ cấp: 1 = Số tiền (VNĐ), 2 = Hệ số (nếu để null khi có phụ cấp sẽ lấy theo SalaryValueType).
    /// </summary>
    public int? AllowanceValueType { get; set; }

    /// <summary>
    /// Tên tệp minh chứng tải lên (ví dụ: quyet-dinh-bhxh.pdf, the-bhyt.png). Tùy chọn.
    /// </summary>
    public string? ProofFileName { get; set; }

    /// <summary>
    /// Chuỗi Base64 của tệp minh chứng (.png, .jpg, .jpeg, .svg, .pdf, tối đa 5MB). Tùy chọn.
    /// </summary>
    public string? ProofFileBase64 { get; set; }

    /// <summary>
    /// ID nhân sự thực hiện tạo bản ghi (mặc định 6 - Chuyên viên nhân sự demo).
    /// </summary>
    public int CreatedBy { get; set; } = 6;
}

/// <summary>
/// Request DTO cập nhật quá trình đóng BHXH / BHYT.
/// </summary>
public sealed class UpdateInsuranceRequest
{
    public int EmployeeId { get; set; }
    public DateTime FromMonth { get; set; }
    public DateTime? ToMonth { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public decimal SalaryValue { get; set; }
    public int SalaryValueType { get; set; } = 1;
    public decimal? AllowanceValue { get; set; }
    public int? AllowanceValueType { get; set; }

    /// <summary>
    /// Tên tệp minh chứng mới (nếu muốn thay đổi tệp minh chứng).
    /// </summary>
    public string? ProofFileName { get; set; }

    /// <summary>
    /// Chuỗi Base64 tệp minh chứng mới. Nếu để null/rỗng sẽ giữ nguyên tệp minh chứng cũ.
    /// </summary>
    public string? ProofFileBase64 { get; set; }

    /// <summary>
    /// ID nhân sự thực hiện cập nhật (mặc định 6 - Chuyên viên nhân sự demo).
    /// </summary>
    public int UpdatedBy { get; set; } = 6;
}
