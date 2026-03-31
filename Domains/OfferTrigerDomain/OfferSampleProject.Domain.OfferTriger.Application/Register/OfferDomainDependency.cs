using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Domain.OfferTriger.Application.Abstractions;
using OfferSampleProject.Domain.OfferTriger.Application.Services;

using OfferSampleProject.Core.Scheduling.Abstractions;
using OfferSampleProject.Domain.OfferTriger.Libraries.Models;
using OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;
using OfferSampleProject.Domain.OfferTriger.Repositories.Repositories;
public static class OfferDomainDependency
{
    public static void OfferDomainDependencyRegister(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ReminderScheduleConfigModel>(configuration.GetSection("ReminderSchedule"));
        services.AddScoped<IScheduledJob, OfferTriggerJob>();
        services.AddScoped<IOfferTriggerApplication, OfferTriggerApplication>();
        services.AddScoped<IOfferTriggerHistoryServices, OfferTriggerHistoryServices>();
        services.AddScoped<IOfferTriggerRepository, OfferTriggerRepository>();
        services.AddScoped<IOfferTriggerHistoryRepository, OfferTriggerHistoryRepository>();
    }

    public static void OfferDomainAppRegister(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var jobs = scope.ServiceProvider
                        .GetRequiredService<IEnumerable<IScheduledJob>>();
        app.SchedulingAppRegister(jobs);
    }
}