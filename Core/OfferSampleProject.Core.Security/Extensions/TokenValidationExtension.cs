using Microsoft.AspNetCore.Http;

using OfferSampleProject.Core.Security.Abractions;
using OfferSampleProject.Core.Security.Models;
using OfferSampleProject.Core.Security.Other;

using OfferSampleProject.Core.Dependency.Extensions;

public static class TokenValidationExtension
{
    //HTTP request üzerinden UserSecurityContext al
    public static async Task<UserSecurityContext?> ResolveUserAsync(this IHttpContextAccessor contextAccessor)
    {
        if (contextAccessor is null)
            return null;
        var request = contextAccessor.HttpContext?.Request;
        return await request.ResolveUserAsync();
    }
    public static async Task<UserSecurityContext?> ResolveUserAsync(this HttpRequest httpRequest)
    {
        if (httpRequest is null)
            return null;

        // TokenValidationService'i static resolver üzerinden al
        var tokenValidation = DependencyResolverExtensions.GetService<ITokenValidationService>();
        if (tokenValidation is null)
            return null;

        var tokenData = await tokenValidation.ValidateAndResolveAsync(httpRequest);
        return tokenData;
    }

    public static async Task<string?> GetCurrentUserIdAsync(this IHttpContextAccessor contextAccessor)
    {
        var context = await contextAccessor.ResolveUserAsync();
        return context?.UserId;
    }

    public static async Task<string?> GetCurrentUserIdAsync(this HttpRequest httpRequest)
    {
        var context = await httpRequest.ResolveUserAsync();
        return context?.UserId;
    }

    public static async Task<UserRoleEnum?> GetCurrentUserRoleAsync(this IHttpContextAccessor contextAccessor)
    {
        var context = await contextAccessor.ResolveUserAsync();
        return context?.UserRoleData;
    }
    public static async Task<UserRoleEnum?> GetCurrentUserRoleAsync(this HttpRequest httpRequest)
    {
        var context = await httpRequest.ResolveUserAsync();
        return context?.UserRoleData;
    }
}