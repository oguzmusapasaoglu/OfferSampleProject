namespace OfferSampleProject.Core.Scheduling.Abstractions;
public interface IScheduledJob
{
    string CronExpression { get; }
    Task ExecuteAsync(CancellationToken ct);
}