using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Domain.Authentication.Application.Services;
using OfferSampleProject.Domain.Authentication.Application.Services.Interfaces;

public static class AuthenticationDomainDependency
{
    public static void AuthenticationDomainDependencyRegister(this IServiceCollection services)
    {
        // Users
        services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
    }
}
