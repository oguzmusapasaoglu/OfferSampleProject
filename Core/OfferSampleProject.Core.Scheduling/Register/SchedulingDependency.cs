using Hangfire;
using Hangfire.Mongo;
using Hangfire.Mongo.Migration.Strategies;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Core.Scheduling.Abstractions;

using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;

public static class SchedulingDependency
{
    public static void SchedulingDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        var storage = configuration
            .GetSection("Hangfire:Storage")
            .Get<MongoDbConnectionConfig>();

        // MongoStorageOptions oluştur
        var options = new MongoStorageOptions
        {
            MigrationOptions = new MongoMigrationOptions
            {
                // DEV ortamı için: eski veriyi silip yeni schema ile başlat
                MigrationStrategy = new DropMongoMigrationStrategy()
            }
        };

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseMongoStorage(
                $"{storage.ConnectionString}/{storage.DatabaseName}",
                options
            )
        );

        services.AddHangfireServer();
    }

    public static void SchedulingAppRegister(this WebApplication app, IEnumerable<IScheduledJob> jobs)
    {
        app.UseHangfireDashboard("/hangfire");

        foreach (var job in jobs)
        {
            RecurringJob.AddOrUpdate(
                job.GetType().Name,
                () => job.ExecuteAsync(CancellationToken.None),
                job.CronExpression);
        }
    }
}