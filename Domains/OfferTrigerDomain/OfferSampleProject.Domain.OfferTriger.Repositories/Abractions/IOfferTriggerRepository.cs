using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;

namespace OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;

public interface IOfferTriggerRepository
{
    Task<ResponseBase<OfferTriggerEntity>> TriggerOfferCreationAsync(OfferTriggerEntity entity, CancellationToken cancellationToken = default);
    Task<IEnumerable<OfferTriggerEntity>> GetDueTodayAsync(DateOnly today, CancellationToken ct);
    Task<OfferTriggerEntity?> GetByOfferIdAsync(string OfferId, CancellationToken ct);
    Task SaveOrUpdateAsync(OfferTriggerEntity state, CancellationToken ct);
    Task CompleteAsync(string ıd, CancellationToken cancellationToken);
}
