using Mapster;

using OfferSampleProject.Domain.OfferTriger.Application.Abstractions;

using System.Linq.Expressions;
using OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;
using OfferSampleProject.Domain.OfferTriger.Libraries.Models;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;

namespace OfferSampleProject.Domain.OfferTriger.Application.Services;

public class OfferTriggerHistoryServices : IOfferTriggerHistoryServices
{
    private readonly IOfferTriggerHistoryRepository _historyRepo;
    //private readonly IMapper _mapper;
    public OfferTriggerHistoryServices(IOfferTriggerHistoryRepository historyRepo)
    {
        _historyRepo = historyRepo;
    }

    public async Task<OfferTriggerHistoryModel> GetSingleDataById(string id, CancellationToken ct)
    {
        var entity = await _historyRepo.GetSingleById(id, ct);
        return entity.Adapt<OfferTriggerHistoryModel>();
    }
    
    public async Task<OfferTriggerHistoryModel> GetByOfferIdAsync(string OfferId, CancellationToken ct)
    {
        var entity = await _historyRepo.GetByOfferIdAsync(OfferId, ct);
        return entity.Adapt<OfferTriggerHistoryModel>();
    }

    public async Task<IEnumerable<OfferTriggerHistoryModel>> GetByFilterAsync(OfferTriggerHistoryFilterModel request, CancellationToken ct)
    {
        var filter = GetPredicate(request);
        var result = await _historyRepo.GetAllByFilter(filter, ct);
        return result.Adapt<IEnumerable<OfferTriggerHistoryModel>>();
    }

    #region Private Methods
    private Expression<Func<OfferTriggerHistoryEntity, bool>> GetPredicate(OfferTriggerHistoryFilterModel request)
    {
        return q =>
            (!request.TriggeredStart.HasValue || q.TriggeredAt >= request.TriggeredStart.Value) &&
            (!request.TriggeredEnd.HasValue || q.TriggeredAt <= request.TriggeredEnd.Value) &&
            (!request.EmailSuccess.HasValue || q.EmailSuccess == request.EmailSuccess.Value) &&
            (!request.SmsSuccess.HasValue || q.SmsSuccess == request.SmsSuccess.Value) &&
            (!request.WhatsAppSuccess.HasValue || q.WhatsAppSuccess == request.WhatsAppSuccess.Value);
    }
    #endregion
}