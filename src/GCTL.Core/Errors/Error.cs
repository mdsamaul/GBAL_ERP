namespace GCTL.Core.Errors;

public enum ErrorCategory
{
    Failure,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden
}

public sealed record Error
{
    public Error(string code, string message, ErrorCategory category = ErrorCategory.Failure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        if (!Enum.IsDefined(category))
        {
            throw new ArgumentOutOfRangeException(nameof(category));
        }

        Code = code;
        Message = message;
        Category = category;
    }

    public string Code { get; }
    public string Message { get; }
    public ErrorCategory Category { get; }
}
