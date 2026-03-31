using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Core.Common.Configuration;

public static class CoreDependency
{
    public static void CoreDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        configuration.Initialize();
        services.AddHttpContextAccessor();
        services.CommunicationDependencyRegister(configuration);
    }
}