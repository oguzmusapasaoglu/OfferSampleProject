using MapsterMapper;

using Microsoft.Extensions.Logging;

using OfferSampleProject.Domain.Offer.Application.Cache.Abractions;

using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Infrastructure.Cache.Abstractions;
using OfferSampleProject.Domain.Offer.Libraries.Models;
using OfferSampleProject.Domain.Offer.Repositories.Abractions;

namespace OfferSampleProject.Domain.Offer.Application.Cache;

public sealed class OfferCache
    : BaseCacheRepository<OfferModel>, IOfferCache
{
    private readonly IOfferRepository _repository;
    private readonly IMapper _mapper;
    public OfferCache(IRedisCacheAdapter cache, IOfferRepository repository,
        IMapper mapper, ILogger<BaseCacheRepository<OfferModel>> logger)
    : base(cache, logger)
    {
        _repository = repository;
        _mapper = mapper;
    }

    protected override string CacheKey => "lead-quotations:all";
    protected override TimeSpan? CacheTtl => TimeSpan.FromMinutes(5);

    protected override async Task<List<OfferModel>> FillDataAsync()
    {
        var data = await _repository.GetAll();
        return _mapper.Map<List<OfferModel>>(data)
               ?? new List<OfferModel>();
    }

    public Task<OfferModel> GetByIdForMeAsync(string id, string userId)
    {
        var predicate = PredicateBuilderHelper.True<OfferModel>();
        predicate = predicate.And(x => x.Id == id && x.UserId == userId);
        var result = GetSingleByFilterAsync(predicate.Compile());
        return result;
    }

    public Task AddAsync(OfferModel data)
    {
        throw new NotImplementedException();
    }
}
