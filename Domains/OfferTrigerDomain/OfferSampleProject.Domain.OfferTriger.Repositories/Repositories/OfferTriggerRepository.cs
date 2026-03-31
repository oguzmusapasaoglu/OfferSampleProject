using Microsoft.Extensions.Logging;

using OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Infrastructure.Mongo.Repositories;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;
using OfferSampleProject.Core.Infrastructure.Mongo.Context;

namespace OfferSampleProject.Domain.OfferTriger.Repositories.Repositories;

public class OfferTriggerRepository : MongoRepositoryBase<OfferTriggerEntity>, IOfferTriggerRepository
{
    private readonly ILogger<OfferTriggerRepository> _logger;

    public OfferTriggerRepository(MongoContext context, ILogger<OfferTriggerRepository> logger, ILogger<MongoRepositoryBase<OfferTriggerEntity>> baseLogger)
        : base(context, baseLogger)
    {
        _logger = logger;
    }

    public async Task<ResponseBase<OfferTriggerEntity>> TriggerOfferCreationAsync(OfferTriggerEntity entity, CancellationToken cancellationToken = default)
    {
        var existingOffer = await GetSingleByFilter(x => x.OfferId == entity.OfferId, cancellationToken);
        if (existingOffer != null)
            return ResponseHelper.ErrorResponse<OfferTriggerEntity>("Bu teklif zaten mevcut");

        var result = await base.InsertOneAsync(entity, cancellationToken);
        return result;
    }

    public async Task<IEnumerable<OfferTriggerEntity>> GetDueTodayAsync(DateOnly today, CancellationToken ct)
    {
        try
        {
            return await GetAllByFilter(x => x.NextTriggerDate == today && !x.IsCompleted, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting due triggers for date: {Date}", today);
            throw;
        }
    }

    public async Task<OfferTriggerEntity?> GetByOfferIdAsync(string OfferId, CancellationToken ct)
    {
        try
        {
            return await GetSingleByFilter(x => x.OfferId == OfferId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting trigger state. OfferId: {OfferId}", OfferId);
            throw;
        }
    }

    public async Task SaveOrUpdateAsync(OfferTriggerEntity entity, CancellationToken ct)
    {
        var existing = await GetByOfferIdAsync(entity.OfferId, ct);

        if (existing is null)
        {
            var result = await base.InsertOneAsync(entity, ct);
            if (result.status != ResultEnum.Success)
                _logger.LogError("Insert failed. OfferId: {OfferId}, Errors: {Errors}", entity.OfferId, string.Join(", ", result.messageList));
        }
        else
        {
            entity.Id = existing.Id;
            var result = await base.UpdateOneAsync(entity, ct);
            if (result.status != ResultEnum.Success)
                _logger.LogError("Update failed. OfferId: {OfferId}, Errors: {Errors}", entity.OfferId, string.Join(", ", result.messageList));
        }
    }
    public async Task CompleteAsync(string OfferId, CancellationToken ct)
    {
        var trigger = await GetByOfferIdAsync(OfferId, ct);
        if (trigger is null) return;

        trigger.IsCompleted = true;
        await UpdateOneAsync(trigger, ct);
    }
}