using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using OfferSampleProject.Domain.OfferTriger.Application.Abstractions;

using OfferSampleProject.Core.Scheduling.Abstractions;
using OfferSampleProject.Domain.OfferTriger.Libraries.Models;

namespace OfferSampleProject.Domain.OfferTriger.Application.Services;

public class OfferTriggerJob : IScheduledJob
{
    public string CronExpression => _scheduleConfig.Value.CronExpression;

    private readonly IOfferTriggerApplication _application;
    private readonly IOptions<ReminderScheduleConfigModel> _scheduleConfig;
    private readonly ILogger<OfferTriggerJob> _logger;

    public OfferTriggerJob(
        IOfferTriggerApplication application,
        IOptions<ReminderScheduleConfigModel> scheduleConfig,
        ILogger<OfferTriggerJob> logger)
    {
        _application = application;
        _scheduleConfig = scheduleConfig;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken ct)
    {
        _logger.LogInformation("OfferTriggerJob started.");
        await _application.ProcessDailyTriggersAsync(ct);
        _logger.LogInformation("OfferTriggerJob completed.");
    }
}