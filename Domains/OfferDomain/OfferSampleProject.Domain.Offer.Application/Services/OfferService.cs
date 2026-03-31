using Mapster;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.Extensions.Configuration;

using OfferSampleProject.Domain.Offer.Application.Cache.Abractions;
using OfferSampleProject.Domain.Offer.Application.Services.Abractions;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Logging.Helper;
using OfferSampleProject.Core.Security.Other;
using OfferSampleProject.Domain.Offer.Repositories.Abractions;
using OfferSampleProject.Domain.OfferTriger.Repositories.Abractions;
using OfferSampleProject.Domain.Users.Application.Cache.Abractions;
using OfferSampleProject.Core.Security.Abractions;
using OfferSampleProject.Domain.Offer.Libraries.Models;
using OfferSampleProject.Domain.Offer.Libraries.Entities;
using OfferSampleProject.Domain.OfferTriger.Libraries.Models;
using OfferSampleProject.Domain.OfferTriger.Libraries.Entities;
using OfferSampleProject.Domain.Offer.Libraries.Other;

namespace OfferSampleProject.Domain.Offer.Application.Services;

public class OfferService : IOfferService
{
    #region Constructor    
    private readonly IOfferRepository _repository;
    private readonly IOfferTriggerRepository _offerTriggerRepository;
    private readonly IOfferCache _cache;
    private readonly IUsersCache _usersCache;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITokenValidationService _tokenValidation;
    private readonly IConfiguration _configuration;
    public OfferService(
        IHttpContextAccessor httpContextAccessor,
        IOfferCache cache,
        IUsersCache usersCache,
        IOfferRepository repository,
        IOfferTriggerRepository offerTriggerRepository,
        ITokenValidationService tokenValidation,
        IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _repository = repository;
        _offerTriggerRepository = offerTriggerRepository;
        _cache = cache;
        _usersCache = usersCache;
        _tokenValidation = tokenValidation;
        _configuration = configuration;
    }
    #endregion

    #region Public Methods
    public async Task<ResponseBase<OfferModel>> Create(OfferCreateOrUpdateModel rData, CancellationToken cancellationToken)
    {
        var cuurUser = await _httpContextAccessor.ResolveUserAsync();
        if (cuurUser is null)
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.TokenValidationFailed);

        if (await _repository.ExistsForCustomerAndStatusAsync(rData.Customer.CompanyName, rData.QuotationNo, rData.QuotationSubject))
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataIsInUse);
        var entity = rData.Adapt<OfferEntity>();
        entity.UserId = cuurUser.UserId;

        var result = await _repository.InsertOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return result.messageList.Any()
                ? ResponseHelper.ErrorResponse<OfferModel>(result.messageList)
                : ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.ProcessFailedResult);

        var steps = _configuration.GetSection("ReminderSchedule:Steps").Get<List<TriggerStepOption>>();
        var nextTriggerDayCount = (steps != null)
            ? steps.First().DaysAfterQuotation
            : 1;

        var offerTriggerResult = await _offerTriggerRepository.TriggerOfferCreationAsync(new OfferTriggerEntity
        {
            OfferId = entity.Id,
            QuotationDate = entity.QuotationDate,
            CurrentOrder = 0,
            NextTriggerDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(nextTriggerDayCount),
            LastTriggeredAt = null,
            IsCompleted = false
        }, cancellationToken);

        await _cache.RefreshAsync();

        return result.result.data.Adapt<OfferModel>().SuccessResponse();
    }
    public async Task<ResponseBase<OfferModel>> Update(string id, OfferCreateOrUpdateModel rData, CancellationToken cancellationToken)
    {
        if (id.IsNullOrEmpty())
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var existing = await _repository.GetSingleById(id, cancellationToken);
        if (existing is null)
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var currentUser = await _httpContextAccessor.ResolveUserAsync();
        if (currentUser is null || (currentUser.UserRoleData != UserRoleEnum.Admin && existing.UserId != currentUser.UserId))
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.UnauthorizedAccess);

        var entity = rData.Adapt<OfferEntity>();
        entity.Id = existing.Id;
        entity.UserId = existing.UserId;

        var result = await _repository.UpdateOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return result.messageList.Any()
                ? ResponseHelper.ErrorResponse<OfferModel>(result.messageList)
                : ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.ProcessFailedResult);

        // QuotationStatus Active dışına çıkmışsa trigger'ı kapat
        if (entity.QuotationStatus != QuotationStatusEnum.Active &&
            existing.QuotationStatus != entity.QuotationStatus)
        {
            await _offerTriggerRepository.CompleteAsync(entity.Id, cancellationToken);
        }

        await _cache.RefreshAsync();
        return result.result.data.Adapt<OfferModel>().SuccessResponse();
    }
    public async Task<ResponseBase<OfferModel>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<OfferModel> request)
    {
        // Validation
        if (id.IsNullOrEmpty())
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var entity = await _repository.GetSingleById(id, cancellationToken);
        if (entity == null)
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var cuurUser = await _httpContextAccessor.ResolveUserAsync();
        if (cuurUser is null || (cuurUser.UserRoleData != UserRoleEnum.Admin && entity.UserId != cuurUser.UserId))
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.UnauthorizedAccess);

        // Apply patch
        var model = entity.Adapt<OfferModel>();

        if (await _repository.ExistsForCustomerAndStatusAsync(model.Customer.CompanyName, model.QuotationNo, model.QuotationSubject, model.Id))
            return ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataIsInUse);

        request.ApplyTo(model);
        model.Adapt(entity); // Map back to entity

        // Save - validation repository'de yapılıyor
        var result = await _repository.UpdateOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return ResponseHelper.ErrorResponse<OfferModel>(result.messageList);

        // Success
        if (model.QuotationStatus == QuotationStatusEnum.Approved || model.QuotationStatus == QuotationStatusEnum.Rejected)
        {
            var offerTrigerEntity = await _offerTriggerRepository.GetByOfferIdAsync(model.Id, cancellationToken);
            offerTrigerEntity.ActivationStatus = ActivationStatusEnum.Passive;
            offerTrigerEntity.IsCompleted = true;
            await _offerTriggerRepository.SaveOrUpdateAsync(offerTrigerEntity, cancellationToken);
        }
        await _cache.RefreshAsync();
        return model.SuccessResponse();
    }

    #region Admin Only
    public async Task<ResponseBase<IEnumerable<OfferListModel>>> GetDataByFilterForAdmin(OfferFilterModel request)
    {
        var currUser = await _httpContextAccessor.ResolveUserAsync();
        if (currUser.UserRoleData != UserRoleEnum.Admin)
            return ResponseHelper.ErrorResponse<IEnumerable<OfferListModel>>(ExceptionMessages.UnauthorizedAccess);

        var filter = GetPredicate(request);
        var cachedData = await _cache.GetByFilterAsync(filter);

        if (cachedData.DataIsNullOrEmpty())
            return ResponseHelper.ErrorResponse<IEnumerable<OfferListModel>>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var userData = await _usersCache.GetAllAsync();
        var resultData = cachedData
            .Select(q =>
            {
                var item = q.Adapt<OfferListModel>();
                item.UserFullName = userData.FirstOrDefault(u => u.Id == q.UserId)?.NameSurname ?? string.Empty;
                return item;
            }).ToList();

        if (request.paginationRequest is null)
            return resultData.AsEnumerable().SuccessResponse();

        var pagination = ResponseHelper.PaginationResponse(ref cachedData, request.paginationRequest);
        return resultData.AsEnumerable().SuccessResponse(pagination);
    }
    public async Task<ResponseBase<OfferListModel>> GetSingleDataByFilterForAdmin(OfferFilterModel request)
    {
        var currUser = await _httpContextAccessor.ResolveUserAsync();
        if (currUser.UserRoleData != UserRoleEnum.Admin)
            return ResponseHelper.ErrorResponse<OfferListModel>(ExceptionMessages.UnauthorizedAccess);

        var filter = GetPredicate(request);
        var cachedData = await _cache.GetSingleByFilterAsync(filter);

        var userData = await _usersCache.GetAllAsync();
        var resultData = cachedData.Adapt<OfferListModel>();
        if (resultData is null)
            return ResponseHelper.ErrorResponse<OfferListModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        resultData.UserFullName = userData.FirstOrDefault(u => u.Id == cachedData.UserId)?.NameSurname ?? string.Empty;
        return resultData.SuccessResponse();
    }
    public async Task<ResponseBase<OfferListModel>> GetSingleDataByIdForAdmin(string id)
    {
        var currUser = await _httpContextAccessor.ResolveUserAsync();
        if (currUser.UserRoleData != UserRoleEnum.Admin)
            return ResponseHelper.ErrorResponse<OfferListModel>(ExceptionMessages.UnauthorizedAccess);

        var cachedData = await _cache.GetByIdAsync(id);
        var userData = await _usersCache.GetAllAsync();
        var resultData = cachedData.Adapt<OfferListModel>();
        if (resultData is null)
            return ResponseHelper.ErrorResponse<OfferListModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        resultData.UserFullName = userData.FirstOrDefault(u => u.Id == cachedData.UserId)?.NameSurname ?? string.Empty;
        return resultData.SuccessResponse();
    }
    #endregion

    public async Task<ResponseBase<OfferModel>> GetSingleDataByIdForUser(string id)
    {
        var cuurUserId = await _httpContextAccessor.GetCurrentUserIdAsync();
        var returnData = await _cache.GetByIdForMeAsync(id, cuurUserId);
        return returnData is null
            ? ResponseHelper.ErrorResponse<OfferModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
            : returnData.SuccessResponse();
    }
    public async Task<ResponseBase<IEnumerable<OfferModel>>> GetMyOfferData(OfferFilterModel request)
    {
        var currentUser = await _httpContextAccessor.GetCurrentUserIdAsync();
        if (currentUser is null)
            return ResponseHelper.ErrorResponse<IEnumerable<OfferModel>>(ExceptionMessages.TokenException);

        var filter = GetPredicate(request, currentUser);

        var returnData = await _cache.GetByFilterAsync(filter);
        return returnData.DataIsNullOrEmpty()
           ? ResponseHelper.ErrorResponse<IEnumerable<OfferModel>>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
           : returnData.SuccessResponse();
    }
    #endregion

    #region Private Methods
    private Func<OfferModel, bool> GetPredicate(OfferFilterModel request, string? userId = null)
    {
        var predicate = PredicateBuilderHelper.True<OfferModel>();
        if (request.QuotationSubject.IsNotNullOrEmpty())
            predicate = predicate.And(q => q.QuotationSubject == request.QuotationSubject);

        if (request.QuotationDateStart.HasValue && request.QuotationDateEnd.HasValue)
            predicate = predicate.And(c => c.QuotationDate >= request.QuotationDateStart && c.QuotationDate <= request.QuotationDateEnd);

        if (request.QuotationStatus.HasValue)
            predicate = predicate.And(c => c.QuotationStatus == request.QuotationStatus);

        if (request.CompanyName.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.Customer != null &&
                    c.Customer.CompanyName.IsNotNullOrEmpty() &&
                    c.Customer.CompanyName.Contains(request.CompanyName));

        if (userId.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.UserId == userId);

        return predicate.Compile();
    }
    #endregion
}