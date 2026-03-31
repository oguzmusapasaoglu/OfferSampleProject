using OfferSampleProject.Core.Infrastructure.Mongo.Abstractions;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;

namespace OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;

public interface IOfferTriggerHistoryRepository : IMongoRepository<OfferTriggerHistoryEntity>
{
    Task<OfferTriggerHistoryEntity> GetByOfferIdAsync(string OfferId, CancellationToken ct);
    Task AddAsync(OfferTriggerHistoryEntity entity, CancellationToken ct);
}