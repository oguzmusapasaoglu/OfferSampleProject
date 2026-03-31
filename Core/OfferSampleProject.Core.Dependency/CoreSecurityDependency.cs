using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class CoreSecurityDependency
{
    public static IServiceCollection ConfigureWebDefaults(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddCors(options =>
        {
            var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

            options.AddPolicy("AllowSpecificOrigin", builder =>
            {
                builder.WithOrigins(allowedOrigins).AllowCredentials().AllowAnyMethod().AllowAnyHeader().WithExposedHeaders("Set-Cookie");
            });
        });

        return services;
    }
}
