namespace MISEDU.InsuranceDemo.Domain.Entities;

/// <summary>
/// Danh mục Chức danh khoa học (ánh xạ bảng hrScientificTitle).
/// </summary>
public class HrScientificTitle : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<HrEmployee> Employees { get; set; } = new List<HrEmployee>();
}
