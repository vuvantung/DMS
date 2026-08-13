namespace DMS.Shared.Results;

public enum ErrorType
{
    None = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5
}

public class Result
{
    protected Result(bool isSuccess, string? error, ErrorType errorType)
    {
        if (isSuccess && error is not null)
        {
            throw new ArgumentException("Successful result cannot have an error.", nameof(error));
        }

        if (!isSuccess && string.IsNullOrWhiteSpace(error))
        {
            throw new ArgumentException("Failed result must have an error.", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public string? Error { get; }

    public ErrorType ErrorType { get; }

    public static Result Success() => new(true, null, ErrorType.None);

    public static Result Failure(string error, ErrorType errorType = ErrorType.Validation) =>
        new(false, error, errorType);

    public static Result NotFound(string error) => Failure(error, ErrorType.NotFound);

    public static Result Conflict(string error) => Failure(error, ErrorType.Conflict);

    public static Result<T> Success<T>(T value) => Result<T>.Success(value);

    public static Result<T> Failure<T>(string error, ErrorType errorType = ErrorType.Validation) =>
        Result<T>.Failure(error, errorType);

    public static Result<T> NotFound<T>(string error) => Result<T>.Failure(error, ErrorType.NotFound);

    public static Result<T> Conflict<T>(string error) => Result<T>.Failure(error, ErrorType.Conflict);
}

public class Result<T> : Result
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, string? error, ErrorType errorType)
        : base(isSuccess, error, errorType)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access value of a failed result.");

    public static Result<T> Success(T value) => new(value, true, null, ErrorType.None);

    public new static Result<T> Failure(string error, ErrorType errorType = ErrorType.Validation) =>
        new(default, false, error, errorType);
}
