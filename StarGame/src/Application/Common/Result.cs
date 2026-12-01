namespace StarGame.Application.Common;

public class Result
{
    public bool IsSuccess { get; }
    public ErrorType ErrorType { get; }
    public string? Message { get; }

    private Result(bool isSuccess, ErrorType errorType, string? message)
    {
        IsSuccess = isSuccess;
        ErrorType = errorType;
        Message = message;
    }

    public static Result Success() => new(true, ErrorType.None, null);
    public static Result NotFound(string message) => new(false, ErrorType.NotFound, message);
    public static Result Invalid(string message) => new(false, ErrorType.Validation, message);
}