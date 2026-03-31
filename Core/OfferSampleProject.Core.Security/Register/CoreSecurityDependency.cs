using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Core.Security.Abractions;
using OfferSampleProject.Core.Security.Cache;
using OfferSampleProject.Core.Security.Cache.Abractions;
using OfferSampleProject.Core.Security.Services;

public static class CoreSecurityDependency
{
    public static void CoreSecurityDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        // Core Security servisleri
        services.AddScoped<ITokenValidationService, TokenValidationService>();
        services.AddScoped<ITokenGeneratorServices, TokenGeneratorServices>();
        services.AddScoped<ITokenSessionCache, TokenSessionCache>();
        services.AddSingleton<IRsaKeyProvider, RsaKeyProvider>();
    }
}