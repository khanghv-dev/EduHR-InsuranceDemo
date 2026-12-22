namespace MISEDU.InsuranceDemo.Application.Abstractions;

/// <summary>
/// Giao diện dịch vụ xử lý và lưu trữ tệp minh chứng bảo hiểm dạng Base64.
/// </summary>
public interface IFileService
{
    /// <summary>
    /// Lưu tệp từ chuỗi Base64 (hỗ trợ cả chuỗi thuần và Data URI) vào thư mục lưu trữ an toàn.
    /// </summary>
    /// <param name="base64Content">Chuỗi nội dung Base64 của tệp minh chứng.</param>
    /// <param name="originalFileName">Tên tệp gốc (dùng để xác định phần mở rộng hợp lệ).</param>
    /// <param name="subFolder">Thư mục con phân loại (mặc định: evidences).</param>
    /// <param name="cancellationToken">Token hủy tác vụ.</param>
    /// <returns>Đường dẫn tương đối để truy cập tệp đã lưu (ví dụ: /uploads/evidences/...).</returns>
    Task<string> SaveBase64FileAsync(
        string base64Content,
        string originalFileName,
        string subFolder = "evidences",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Xóa tệp minh chứng theo đường dẫn tương đối nếu tồn tại.
    /// </summary>
    Task<bool> DeleteFileAsync(string? relativeFilePath, CancellationToken cancellationToken = default);
}
