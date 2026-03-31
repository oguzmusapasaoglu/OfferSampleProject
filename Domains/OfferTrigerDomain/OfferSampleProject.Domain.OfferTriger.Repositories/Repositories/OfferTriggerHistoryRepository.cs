using Microsoft.Extensions.Logging;

using OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;

using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;
using OfferSampleProject.Core.Infrastructure.Mongo.Repositories;
using OfferSampleProject.Core.Infrastructure.Mongo.Context;

namespace OfferSampleProject.Domain.OfferTriger.Repositories.Repositories;
public class OfferTriggerHistoryRepository : MongoRepositoryBase<OfferTriggerHistoryEntity>, IOfferTriggerHistoryRepository
{
    private readonly ILogger<OfferTriggerHistoryRepository> _logger;
    public OfferTriggerHistoryRepository(MongoContext context, ILogger<OfferTriggerHistoryRepository> logger, ILogger<MongoRepositoryBase<OfferTriggerHistoryEntity>> baseLogger)
        : base(context, baseLogger)
    {
        _logger = logger;
    }

    public async Task<OfferTriggerHistoryEntity> GetByOfferIdAsync(string OfferId, CancellationToken ct)
    {
        try
        {
            return await GetSingleByFilter(x => x.OfferId == OfferId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting trigger history. OfferNo: {OfferNo}", OfferId);
            throw;
        }
    }

    public async Task AddAsync(OfferTriggerHistoryEntity entity, CancellationToken ct)
    {
        var result = await base.InsertOneAsync(entity, ct);
        if (result.status != ResultEnum.Success)
            _logger.LogError("History insert failed. OfferId: {OfferId}", entity.OfferId);
    }
}
