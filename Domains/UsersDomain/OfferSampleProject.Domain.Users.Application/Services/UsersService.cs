using Mapster;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.Extensions.Logging;

using OfferSampleProject.Domain.Users.Application.Cache.Abractions;
using OfferSampleProject.Domain.Users.Application.Services.Abractions;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Communication.Email.Abstractions;
using OfferSampleProject.Core.Communication.Email.Models;
using OfferSampleProject.Core.Logging.Helper;
using OfferSampleProject.Core.Security.Other;
using OfferSampleProject.Domain.Users.Libraries.Models;
using OfferSampleProject.Domain.Users.Libraries.Other;
using OfferSampleProject.Domain.Users.Libraries.Entities;
using OfferSampleProject.Domain.Users.Repositories.Abractions;

namespace OfferSampleProject.Domain.Users.Application.Services;

public class UsersService : IUsersService
{
    #region Constructor
    private readonly IUsersRepository _repository;
    private readonly IUsersCache _cache;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IEmailServices _systemEmailSenderExtensions;
    private readonly ILogger<UsersService> _logger;
    public UsersService(
        IHttpContextAccessor httpContextAccessor,
        IUsersCache cache,
        IUsersRepository repository,
        IEmailServices systemEmailSenderExtensions,
        ILogger<UsersService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _repository = repository;
        _cache = cache;
        _systemEmailSenderExtensions = systemEmailSenderExtensions;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<ResponseBase<UsersModel>> Create(UsersCreateModel rData, CancellationToken cancellationToken)
    {
        var userData = await _httpContextAccessor.ResolveUserAsync();
        if (userData is null)
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.TokenException);

        if (userData.UserRoleData != UserRoleEnum.Admin)
                return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.UnauthorizedAccess);

        if (!await _repository.DataValidationAsync(new UsersEntity { NameSurname = rData.NameSurname, EMail = rData.EMail, GsmNo = rData.GsmNo }))
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataIsInUse);

        var entity = rData.Adapt<UsersEntity>();
        var userPassword = PasswordHelper.GeneratePassword();
        entity.PasswordHash = PasswordHelper.HashPassword(userPassword);
        entity.ApprovalStatus = ApprovalStatusEnum.WaitingNewPassword;

        var result =  await _repository.InsertOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return result.messageList.Any()
                ? ResponseHelper.ErrorResponse<UsersModel>(result.messageList)
                : ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.ProcessFailedResult);

        var emailData = new SystemMailSenderModel
        {
            EmailTo = entity.EMail,
            EmailToName = entity.NameSurname, // Assuming the email is used as the name here
            EmailSubject = "Aramıza Hoş Geldiniz – Teklif Platformu",
            //EmailBody = $"Sayın {entity.NameSurname},\n\nŞifreniz : {userPassword}.\n\n Şifrenizi giriş yaptıktan sonra değiştirmeniz gerekmektedir."
            EmailBody = $"Sayın {entity.NameSurname},\nTeklif Platformuna hoş geldiniz.\n\nGiriş bilgileriniz aşağıda yer almaktadır:" +
            $"\n\nE-posta : {entity.EMail}\nŞifre   : \"{userPassword}\"\n\nİlk girişinizden sonra şifrenizi değiştirmeniz gerekmektedir." +
            $"\n\nGiriş yapmak için: http://teklif.com/login\n\nSaygılarımızla."
        };
        _systemEmailSenderExtensions.SendSystemEmail(emailData, CancellationToken.None).FireAndForget(_logger);
        await _cache.RefreshAsync();
        return result.result.data
              .Adapt<UsersModel>()
              .SuccessResponse();
    }

    public async Task<ResponseBase<UsersModel>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<UsersModel> request)
    {
        // Validation
        if (id.IsNullOrEmpty())
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var entity = await _repository.GetSingleById(id, cancellationToken);
        if (entity == null)
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        // Apply patch
        var model = entity.Adapt<UsersModel>();
        request.ApplyTo(model);
        model.Adapt(entity); // Map back to entity

        // Save - validation repository'de yapılıyor
        var result = await _repository.UpdateOneAsync(entity, cancellationToken);
        if (result.status != ResultEnum.Success)
            return ResponseHelper.ErrorResponse<UsersModel>(result.messageList);

        // Success
        await _cache.RefreshAsync();
        return model.SuccessResponse();
    }

    public async Task<ResponseBase<IEnumerable<UsersModel>>> GetDataByFilter(UsersFilterModel request)
    {
        var filter = GetPredicate(request);
        var returnData = await _cache.GetByFilterAsync(filter);

        if (returnData.DataIsNullOrEmpty())
            return ResponseHelper.ErrorResponse<IEnumerable<UsersModel>>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        if (request.paginationRequest is null)
            return returnData.AsEnumerable().SuccessResponse();

        var pagination = ResponseHelper.PaginationResponse(ref returnData, request.paginationRequest);
        return returnData.AsEnumerable().SuccessResponse(pagination);
    }

    public async Task<ResponseBase<UsersModel>> GetSingleDataByFilter(UsersFilterModel request)
    {
        var filter = GetPredicate(request);
        var returnData = await _cache.GetSingleByFilterAsync(filter);
        return returnData is null
           ? ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
           : returnData.SuccessResponse();
    }

    public async Task<ResponseBase<UsersModel>> GetSingleDataById(string id)
    {
        var returnData = await _cache.GetByIdAsync(id);
        return returnData is null
            ? ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
            : returnData.SuccessResponse();
    }
    #endregion

    #region Private Methods
    private Func<UsersModel, bool> GetPredicate(UsersFilterModel request)
    {
        var predicate = PredicateBuilderHelper.True<UsersModel>();
        if (request.Title.IsNotNullOrEmpty())
            predicate = predicate.And(q => q.Title.Contains(request.Title));

        if (request.NameSurname.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.NameSurname.Contains(request.NameSurname));

        if (request.GsmNo.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.GsmNo == request.GsmNo);

        if (request.OfficeLocation.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.OfficeLocation == request.OfficeLocation);

        if (request.EMail.IsNotNullOrEmpty())
            predicate = predicate.And(c => c.EMail == request.EMail);

        if (request.UserRoleValue.HasValue)
            predicate = predicate.And(c => c.UserRole == request.UserRoleValue);

        return predicate.Compile();
    }
    #endregion
}