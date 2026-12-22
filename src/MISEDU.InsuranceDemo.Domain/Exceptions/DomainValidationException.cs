namespace MISEDU.InsuranceDemo.Domain.Exceptions;

/// <summary>
/// Ngoại lệ ném ra khi dữ liệu đầu vào hoặc quy tắc nghiệp vụ không hợp lệ (ánh xạ HTTP 400 Bad Request).
/// </summary>
public sealed class DomainValidationException : DomainException
{
    public string ErrorCode { get; }

    public IReadOnlyList<string> Errors { get; }

    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; }

    public DomainValidationException(
        string message,
        IEnumerable<string>? errors = null,
        string errorCode = "VALIDATION_ERROR",
        IReadOnlyDictionary<string, string[]>? fieldErrors = null)
        : base(message)
    {
        ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? "VALIDATION_ERROR" : errorCode;
        Errors = errors?.ToList().AsReadOnly() ?? new List<string> { message }.AsReadOnly();
        FieldErrors = fieldErrors;
    }

    public DomainValidationException(IEnumerable<string> errors, string errorCode = "VALIDATION_ERROR")
        : base("Dữ liệu đầu vào không hợp lệ.")
    {
        ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? "VALIDATION_ERROR" : errorCode;
        var errorList = errors.ToList();
        Errors = errorList.Count > 0
            ? errorList.AsReadOnly()
            : new List<string> { "Dữ liệu đầu vào không hợp lệ." }.AsReadOnly();
    }
}
