namespace MISEDU.InsuranceDemo.Domain.Exceptions;

/// <summary>
/// Ngoại lệ ném ra khi không tìm thấy bản ghi hoặc bản ghi đã bị xóa mềm (ánh xạ HTTP 404 Not Found).
/// </summary>
public sealed class NotFoundException : DomainException
{
    public string ErrorCode { get; }

    public NotFoundException(string message, string errorCode = "NOT_FOUND")
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public NotFoundException(string entityName, object key)
        : base($"Không tìm thấy bản ghi '{entityName}' đang hoạt động với mã định danh '{key}'.")
    {
        ErrorCode = "NOT_FOUND";
    }
}
