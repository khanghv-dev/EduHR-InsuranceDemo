namespace MISEDU.InsuranceDemo.Domain.Entities;

/// <summary>
/// Lớp thực thể cơ sở cho toàn bộ các bảng trong hệ thống.
/// Quy ước thống nhất: Khóa chính kiểu int và IsActived kiểu int (1 = Đang hoạt động, 2 = Đã xóa mềm).
/// </summary>
public abstract class BaseEntity
{
    public const int ActiveStatus = 1;
    public const int SoftDeletedStatus = 2;

    public int Id { get; set; }

    /// <summary>
    /// Trạng thái bản ghi: 1 = Đang hoạt động, 2 = Đã xóa mềm.
    /// </summary>
    public int IsActived { get; set; } = ActiveStatus;
}
