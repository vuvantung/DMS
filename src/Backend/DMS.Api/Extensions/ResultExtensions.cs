using DMS.Shared.Results;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Extensions;

public static class ResultExtensions
{
    public static ActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return new NoContentResult();
        }

        return ToErrorResult(result.ErrorType, result.Error!);
    }

    public static ActionResult<T> ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return new OkObjectResult(result.Value);
        }

        return ToErrorResult(result.ErrorType, result.Error!);
    }

    public static ActionResult<T> ToCreatedResult<T>(this Result<T> result, string actionName, object routeValues)
    {
        if (result.IsSuccess)
        {
            return new CreatedAtActionResult(actionName, null, routeValues, result.Value);
        }

        return ToErrorResult(result.ErrorType, result.Error!);
    }

    private static ObjectResult ToErrorResult(ErrorType errorType, string error)
    {
        var payload = new { message = error };

        return errorType switch
        {
            ErrorType.NotFound => new NotFoundObjectResult(payload),
            ErrorType.Conflict => new ConflictObjectResult(payload),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(payload),
            ErrorType.Forbidden => new ObjectResult(payload) { StatusCode = StatusCodes.Status403Forbidden },
            _ => new BadRequestObjectResult(payload)
        };
    }
}
