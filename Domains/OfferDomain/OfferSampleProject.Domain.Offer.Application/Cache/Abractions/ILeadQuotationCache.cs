using OfferSampleProject.Core.Infrastructure.Cache.Abstractions;
using OfferSampleProject.Domain.Offer.Libraries.Models;

namespace OfferSampleProject.Domain.Offer.Application.Cache.Abractions;

public interface IOfferCache : IBaseCacheService<OfferModel>
{
    Task<OfferModel> GetByIdForMeAsync(string id, string userId);
}