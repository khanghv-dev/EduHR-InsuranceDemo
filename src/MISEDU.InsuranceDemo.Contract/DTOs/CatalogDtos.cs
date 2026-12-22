namespace MISEDU.InsuranceDemo.Contract.DTOs;

/// <summary>
/// DTO phản hồi thông tin bản ghi danh mục (Hình thức hưởng lương, Học hàm, Chức danh khoa học).
/// </summary>
public sealed record CatalogItemDto(
    int Id,
    string Code,
    string Name,
    string? Description,
    int IsActived);

/// <summary>
/// Request DTO tạo mới bản ghi danh mục.
/// </summary>
public sealed class CreateCatalogItemRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

/// <summary>
/// Request DTO cập nhật bản ghi danh mục.
/// </summary>
public sealed class UpdateCatalogItemRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
