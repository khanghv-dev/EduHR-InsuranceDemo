namespace MISEDU.InsuranceDemo.Domain.Entities;

/// <summary>
/// Hồ sơ nhân sự giả lập phục vụ demo Quản lý Bảo hiểm (ánh xạ bảng hrEmployees).
/// </summary>
public class HrEmployee : BaseEntity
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

    // Navigation properties tới 3 bảng danh mục
    public HrSalaryBenefitMethod? SalaryBenefitMethod { get; set; }

    public HrAcademicRank? AcademicRank { get; set; }

    public HrScientificTitle? ScientificTitle { get; set; }

    // Navigation properties tới quá trình BHXH và BHYT
    public ICollection<HrEmployeeSocialInsurance> SocialInsurances { get; set; } = new List<HrEmployeeSocialInsurance>();

    public ICollection<HrEmployeeHealthInsurance> HealthInsurances { get; set; } = new List<HrEmployeeHealthInsurance>();
}
