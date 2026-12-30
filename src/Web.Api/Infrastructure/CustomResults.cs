using SharedKernel;

namespace Web.Api.Infrastructure;

internal static class CustomResults
{
    public static IResult Problem(Error error) => Results.Problem(
        title: error.Code,
        detail: error.Description,
        statusCode: error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
            _ => StatusCodes.Status400BadRequest
        },
        extensions: error is ValidationError validation
            ? new Dictionary<string, object?> { ["errors"] = validation.Errors }
            : null);
}
