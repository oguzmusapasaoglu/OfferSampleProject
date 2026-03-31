using Microsoft.Extensions.DependencyInjection;

namespace OfferSampleProject.Core.Dependency.Extensions;

public static class DependencyResolverExtensions
{
    private static IServiceProvider _provider;

    public static IServiceProvider Provider
    {
        get => _provider;
        set => _provider = value;
    }

    // Program.cs'te app.Services ile çağırılır
    public static void Initialize(this IServiceProvider serviceProvider)
    {
        _provider = serviceProvider;
    }

    public static T GetService<T>()
    {
        try
        {
            using var scope = _provider.CreateScope();
            var services = scope.ServiceProvider.GetRequiredService<T>();
            return services;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static T GetService<T>(this IServiceProvider serviceProvider)
    {
        return serviceProvider.GetRequiredService<T>();
    }
}
