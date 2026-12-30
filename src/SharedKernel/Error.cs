namespace SharedKernel;

public enum ErrorType { Failure, Validation, NotFound, Conflict, Unauthorized, Forbidden, TooManyRequests }

public record Error(string Code, string Description, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Failure(string code, string description) => new(code, description, ErrorType.Failure);
    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);
    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
    public static Error Unauthorized(string code, string description) => new(code, description, ErrorType.Unauthorized);
    public static Error TooManyRequests(string code, string description) => new(code, description, ErrorType.TooManyRequests);
    public static Error Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);
}

public sealed record ValidationError(IReadOnlyDictionary<string, string[]> Errors)
    : Error("Validation.General", "One or more validation errors occurred.", ErrorType.Validation);
