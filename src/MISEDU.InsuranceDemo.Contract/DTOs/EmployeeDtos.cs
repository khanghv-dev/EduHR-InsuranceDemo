namespace MISEDU.InsuranceDemo.Contract.DTOs;

/// <summary>
/// DTO phản hồi thông tin hồ sơ nhân sự kèm tên 3 danh mục liên kết.
/// </summary>
public sealed record EmployeeDto(
    int Id,
    string EmployeeCode,
    string FullName,
    string Gender,
    DateTime DateOfBirth,
    string Email,
    string PhoneNumber,
    string DepartmentName,
    string PositionName,
    int SalaryBenefitMethodId,
    string SalaryBenefitMethodName,
    int AcademicRankId,
    string AcademicRankName,
    int ScientificTitleId,
    string ScientificTitleName,
    int IsActived);

/// <summary>
/// Request DTO thêm mới hồ sơ nhân sự giả lập.
/// </summary>
public sealed class CreateEmployeeRequest
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PositionName { get; set; } = string.Empty;
    public int SalaryBenefitMethodId { get; set; }
    public int AcademicRankId { get; set; }
    public int ScientificTitleId { get; set; }
}

/// <summary>
/// Request DTO cập nhật hồ sơ nhân sự giả lập.
/// </summary>
public sealed class UpdateEmployeeRequest
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PositionName { get; set; } = string.Empty;
    public int SalaryBenefitMethodId { get; set; }
    public int AcademicRankId { get; set; }
    public int ScientificTitleId { get; set; }
}
