namespace MISEDU.InsuranceDemo.Domain.Entities;

/// <summary>
/// Danh mục Hình thức hưởng lương (ánh xạ bảng hrSalaryBenefitMethod).
/// </summary>
public class HrSalaryBenefitMethod : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<HrEmployee> Employees { get; set; } = new List<HrEmployee>();
}
