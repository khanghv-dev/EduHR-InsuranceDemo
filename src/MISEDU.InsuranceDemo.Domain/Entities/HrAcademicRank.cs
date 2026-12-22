namespace MISEDU.InsuranceDemo.Domain.Entities;

/// <summary>
/// Danh mục Học hàm (ánh xạ bảng hrAcademicRank).
/// </summary>
public class HrAcademicRank : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<HrEmployee> Employees { get; set; } = new List<HrEmployee>();
}
