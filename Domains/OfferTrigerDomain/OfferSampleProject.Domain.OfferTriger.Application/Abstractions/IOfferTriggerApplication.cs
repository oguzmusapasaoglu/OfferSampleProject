namespace OfferSampleProject.Domain.OfferTriger.Application.Abstractions;
public interface IOfferTriggerApplication
{
    Task ProcessDailyTriggersAsync(CancellationToken ct);
}
