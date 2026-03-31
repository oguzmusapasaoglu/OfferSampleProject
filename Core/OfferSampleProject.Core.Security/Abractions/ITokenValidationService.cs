using Microsoft.AspNetCore.Http;

using OfferSampleProject.Core.Security.Models;

namespace OfferSampleProject.Core.Security.Abractions;

public interface ITokenValidationService
{
    Task<string> ValidateToken(HttpRequest request, string tokenHeaderKey = "authorization");
    Task<UserSecurityContext?> ValidateAndResolveAsync(HttpRequest request, string tokenHeaderKey = "authorization");
    string GetCurrentToken(HttpRequest request, string tokenHeaderKey = "authorization");
}