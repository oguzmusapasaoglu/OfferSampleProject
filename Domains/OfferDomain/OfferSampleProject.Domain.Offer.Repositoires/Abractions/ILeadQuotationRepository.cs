using OfferSampleProject.Core.Infrastructure.Mongo.Abstractions;
using OfferSampleProject.Domain.Offer.Libraries.Entities;

namespace OfferSampleProject.Domain.Offer.Repositories.Abractions;

public interface IOfferRepository : IMongoRepository<OfferEntity>
{
    Task<OfferEntity?> GetQuotationByIdAsync(string OfferId, CancellationToken cancellationToken = default);

    Task<IEnumerable<OfferEntity>> GetExpiredQuotationsAsync(DateTime utcNow, CancellationToken cancellationToken = default);

    Task<bool> ExistsForCustomerAndStatusAsync(string companyName, string quotationNo, string quotationSubject, string? id = null);
}