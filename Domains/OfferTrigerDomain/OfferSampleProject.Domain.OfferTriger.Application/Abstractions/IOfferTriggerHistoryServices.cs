using OfferSampleProject.Domain.OfferTriger.Libraries.Models;

namespace OfferSampleProject.Domain.OfferTriger.Application.Abstractions;

public interface IOfferTriggerHistoryServices
{
    Task<OfferTriggerHistoryModel> GetSingleDataById(string id, CancellationToken ct);
    Task<OfferTriggerHistoryModel> GetByOfferIdAsync(string offerNo, CancellationToken ct);
    Task<IEnumerable<OfferTriggerHistoryModel>> GetByFilterAsync(OfferTriggerHistoryFilterModel request, CancellationToken ct);
}