using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Core.Infrastructure.Mongo.Context;
using OfferSampleProject.Core.Infrastructure.Mongo.Register;
using OfferSampleProject.Core.Infrastructure.Mongo.Repositories;

using OfferSampleProject.Core.Infrastructure.Mongo.Configuration;

//public static class MongoDependency
//{
//    public static IServiceCollection MongoDependencyRegister(
//        this IServiceCollection services,
//        IConfiguration configuration, string sectionName = "")
//    {
//        services.Configure<MongoDbConnectionsOptions>(
//            configuration.GetSection(sectionName ?? "MongoDbConnections"));

//        services.AddSingleton<MongoContext>();
//        services.AddHostedService<MongoIndexInitializerHostedService>();

//        return services;
//    }
//}
public static class MongoDependency
{
    public static IServiceCollection MongoDependencyRegister(
        this IServiceCollection services,
        IConfiguration configuration, string sectionName = "MongoDbConnections")
    {
        services.AddSingleton<MongoContext>();
        services.AddHostedService<MongoIndexInitializerHostedService>();

        // ------------------------------
        // Concrete Repository'leri Otomatik Register Et
        // ------------------------------
        var assembly = typeof(MongoRepositoryBase<>).Assembly; // MongoBase repository'lerin olduğu assembly

        var repoTypes = assembly.GetTypes()
            .Where(t =>
                !t.IsAbstract &&
                t.BaseType != null &&
                t.BaseType.IsGenericType &&
                t.BaseType.GetGenericTypeDefinition() == typeof(MongoRepositoryBase<>))
            .ToList();

        foreach (var type in repoTypes)
        {
            // Arayüzü al (IMongoRepository veya kendi interface’in)
            var iface = type.GetInterfaces()
                .FirstOrDefault(i => i != typeof(IDisposable)); // IDisposable dışındaki ilk interface

            if (iface != null)
                services.AddScoped(iface, type);
            else
                services.AddScoped(type); // interface yoksa kendisiyle register et
        }

        return services;
    }
}