using GCTL.Core.Errors;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult FromError(Error error)
    {
        var statusCode = error.Category switch
        {
            ErrorCategory.Validation => StatusCodes.Status400BadRequest,
            ErrorCategory.NotFound => StatusCodes.Status404NotFound,
            ErrorCategory.Conflict => StatusCodes.Status409Conflict,
            ErrorCategory.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCategory.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };
        var details = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode >= 500 ? "The operation could not be completed." : error.Message,
            Detail = statusCode >= 500 ? null : error.Message,
            Instance = HttpContext.Request.Path
        };
        details.Extensions["code"] = error.Code;
        return new ObjectResult(details) { StatusCode = statusCode };
    }
}
