namespace MISEDU.InsuranceDemo.Domain.Abstractions;

/// <summary>
/// Giao diện chuẩn hóa 6 trường truy vết (Audit) cho các bảng nghiệp vụ quá trình bảo hiểm.
/// </summary>
public interface IAuditableEntity
{
    int CreatedBy { get; set; }
    DateTime CreatedAt { get; set; }
    int? UpdatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    int? DeletedBy { get; set; }
    DateTime? DeletedAt { get; set; }
}
