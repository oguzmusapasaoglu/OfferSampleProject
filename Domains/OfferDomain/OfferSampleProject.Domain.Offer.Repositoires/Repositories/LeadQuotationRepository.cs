using FluentValidation;

using Microsoft.Extensions.Logging;

using MongoDB.Driver;

using OfferSampleProject.Domain.Offer.Repositories.Abractions;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Infrastructure.Mongo.Context;
using OfferSampleProject.Core.Infrastructure.Mongo.Repositories;
using OfferSampleProject.Domain.Offer.Libraries.Entities;
using OfferSampleProject.Domain.Offer.Libraries.Other;

namespace OfferSampleProject.Domain.Offer.Repositories.Repositories;

public class OfferRepository : MongoRepositoryBase<OfferEntity>, IOfferRepository
{
    private readonly IValidator<OfferEntity> _validator;
    private readonly ILogger<OfferRepository> _logger;

    public OfferRepository(
        IValidator<OfferEntity> validator,
        ILogger<OfferRepository> logger,
        MongoContext context,
        ILogger<MongoRepositoryBase<OfferEntity>> baseLogger)
        : base(context, baseLogger)
    {
        _validator = validator;
        _logger = logger;
    }

    public override async Task<ResponseBase<OfferEntity>> InsertOneAsync(
        OfferEntity entity,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(entity, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ResponseHelper.ErrorResponse<OfferEntity>(
                validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var existingQuotation = await GetSingleByFilter(
            x => x.QuotationNo == entity.QuotationNo,
            cancellationToken);

        if (existingQuotation != null)
        {
            return ResponseHelper.ErrorResponse<OfferEntity>(
                "Bu teklif numarası zaten kullanılıyor");
        }

        if (entity.QuotationDate == default)
            entity.QuotationDate = DateTime.UtcNow;

        return await base.InsertOneAsync(entity, cancellationToken);
    }

    public override async Task<ResponseBase<OfferEntity>> UpdateOneAsync(
        OfferEntity entity,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(entity, cancellationToken);
        if (!validationResult.IsValid)
        {
            return ResponseHelper.ErrorResponse<OfferEntity>(
                validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var existingQuotation = await GetSingleByFilter(
            x => x.QuotationNo == entity.QuotationNo && x.Id != entity.Id,
            cancellationToken);

        if (existingQuotation != null)
        {
            return ResponseHelper.ErrorResponse<OfferEntity>(
                "Bu teklif numarası başka bir teklif tarafından kullanılıyor");
        }

        return await base.UpdateOneAsync(entity, cancellationToken);
    }

    public async Task<OfferEntity?> GetQuotationByIdAsync(
        string OfferId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await GetSingleByFilter(
                x => x.Id == OfferId,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Offer get by QuotationName failed");
            throw;
        }
    }

    public async Task<IEnumerable<OfferEntity>> GetExpiredQuotationsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await GetAllByFilter(
                x => x.ValidUntil < utcNow &&
                     x.QuotationStatus != QuotationStatusEnum.Rejected,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Offer expiration query failed");
            throw;
        }
    }

    public async Task<bool> ExistsForCustomerAndStatusAsync(string companyName, string quotationNo, string quotationSubject, string? id = null)
    {
        var filter = Builders<OfferEntity>.Filter.And(
            Builders<OfferEntity>.Filter.Eq(
                x => x.Customer.CompanyName, companyName),

            Builders<OfferEntity>.Filter.Eq(
                x => x.QuotationSubject, quotationSubject),

            Builders<OfferEntity>.Filter.Ne(
                x => x.QuotationStatus, QuotationStatusEnum.Active),

            Builders<OfferEntity>.Filter.Ne(
                x => x.QuotationNo, quotationNo)
        );

        if (!string.IsNullOrEmpty(id))
            filter &= Builders<OfferEntity>.Filter.Ne(x => x.Id, id);
        return await Collection.Find(filter).AnyAsync();
    }
}