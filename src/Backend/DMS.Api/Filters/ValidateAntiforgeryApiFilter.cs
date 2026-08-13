using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DMS.Api.Filters;

/// <summary>
/// Validates antiforgery tokens for unsafe HTTP methods without requiring
/// MVC ViewFeatures (AutoValidateAntiforgeryTokenAttribute needs those services).
/// </summary>
public sealed class ValidateAntiforgeryApiFilter : IAsyncActionFilter
{
    private readonly IAntiforgery _antiforgery;

    public ValidateAntiforgeryApiFilter(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var method = context.HttpContext.Request.Method;
        if (HttpMethods.IsGet(method) ||
            HttpMethods.IsHead(method) ||
            HttpMethods.IsOptions(method) ||
            HttpMethods.IsTrace(method))
        {
            await next();
            return;
        }

        var ignore = context.ActionDescriptor.EndpointMetadata
            .OfType<IgnoreAntiforgeryTokenAttribute>()
            .Any();

        if (!ignore)
        {
            try
            {
                await _antiforgery.ValidateRequestAsync(context.HttpContext);
            }
            catch (AntiforgeryValidationException)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    message = "Invalid antiforgery token.",
                });
                return;
            }
        }

        await next();
    }
}
