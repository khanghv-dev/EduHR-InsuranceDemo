namespace MISEDU.InsuranceDemo.Contract.Abstractions;

/// <summary>
/// Lớp chuẩn hóa phản hồi không kèm dữ liệu trả về.
/// </summary>
public class Result : IResult
{
    public bool IsSuccess { get; init; }
    public int StatusCode { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<string>? Errors { get; init; }
    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; init; }

    protected Result(
        bool isSuccess,
        int statusCode,
        string? errorMessage = null,
        IReadOnlyList<string>? errors = null,
        string? errorCode = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        Errors = errors;
        FieldErrors = fieldErrors;
    }

    public static Result Success(int statusCode = 200) =>
        new(true, statusCode);

    public static Result Failure(
        string errorMessage,
        int statusCode = 400,
        IReadOnlyList<string>? errors = null,
        string? errorCode = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null) =>
        new(false, statusCode, errorMessage, errors, errorCode, fieldErrors);

    public static Result<T> Success<T>(T data, int statusCode = 200) =>
        Result<T>.Success(data, statusCode);

    public static Result<T> Failure<T>(
        string errorMessage,
        int statusCode = 400,
        IReadOnlyList<string>? errors = null,
        string? errorCode = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null) =>
        Result<T>.Failure(errorMessage, statusCode, errors, errorCode, fieldErrors);
}

/// <summary>
/// Lớp chuẩn hóa phản hồi có kèm dữ liệu kiểu <typeparamref name="T"/>.
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; init; }

    private Result(
        bool isSuccess,
        T? data,
        int statusCode,
        string? errorMessage = null,
        IReadOnlyList<string>? errors = null,
        string? errorCode = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null)
        : base(isSuccess, statusCode, errorMessage, errors, errorCode, fieldErrors)
    {
        Data = data;
    }

    public static Result<T> Success(T data, int statusCode = 200) =>
        new(true, data, statusCode);

    public new static Result<T> Failure(
        string errorMessage,
        int statusCode = 400,
        IReadOnlyList<string>? errors = null,
        string? errorCode = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null) =>
        new(false, default, statusCode, errorMessage, errors, errorCode, fieldErrors);
}
