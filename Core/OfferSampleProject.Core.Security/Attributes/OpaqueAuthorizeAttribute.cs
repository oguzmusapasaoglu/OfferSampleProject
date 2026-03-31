using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Core.Security.Abractions;

namespace OfferSampleProject.Core.Security.Attributes;

/// <summary>
/// Opaque token doğrulaması yapar.
/// Authentication pipeline'a girmez.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class OpaqueAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;

        // DI üzerinden TokenValidationService al
        var tokenValidator = httpContext.RequestServices
            .GetRequiredService<ITokenValidationService>();

        // OPAQUE token resolve
        var userContext = await tokenValidator.ValidateAndResolveAsync(httpContext.Request);

        if (userContext is null)
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                StatusCode = 401,
                Message = "Unauthorized"
            });
            return;
        }
        // İstersen resolve edilen context'i HttpContext.Items'a koy
        httpContext.Items["UserContext"] = userContext;
    }
}