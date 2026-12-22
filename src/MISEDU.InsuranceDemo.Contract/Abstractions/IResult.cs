namespace MISEDU.InsuranceDemo.Contract.Abstractions;

/// <summary>
/// Giao diện chuẩn hóa kết quả phản hồi từ Application/API.
/// </summary>
public interface IResult
{
    bool IsSuccess { get; }
    int StatusCode { get; }
    string? ErrorCode { get; }
    string? ErrorMessage { get; }
    IReadOnlyList<string>? Errors { get; }
    IReadOnlyDictionary<string, string[]>? FieldErrors { get; }
}
