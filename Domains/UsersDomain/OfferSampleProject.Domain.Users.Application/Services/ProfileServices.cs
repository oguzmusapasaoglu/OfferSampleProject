using Mapster;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;

using OfferSampleProject.Domain.Users.Application.Cache.Abractions;
using OfferSampleProject.Domain.Users.Application.Services.Abractions;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Logging.Helper;
using OfferSampleProject.Domain.Users.Repositories.Abractions;
using OfferSampleProject.Domain.Users.Libraries.Models;

namespace OfferSampleProject.Domain.Users.Application.Services;

public class ProfileServices : IProfileServices
{
    #region Constructor
    private readonly IUsersRepository _repository;
    private readonly IUsersCache _cache;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ProfileServices(
        IHttpContextAccessor httpContextAccessor,
        IUsersCache cache,
        IUsersRepository repository)
    {
        _httpContextAccessor = httpContextAccessor;
        _repository = repository;
        _cache = cache;
    }
    #endregion

    #region Public Methods
    public async Task<ResponseBase<UsersModel>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<UsersModel> request)
    {
        // Validation
        if (id.IsNullOrEmpty())
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning);

        var currentUserId = await _httpContextAccessor.GetCurrentUserIdAsync();
        if (currentUserId.IsNullOrEmpty() || currentUserId.IsMatchIgnoreCase(id))
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.UnauthorizedAccess, ResultEnum.Warning);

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

    public async Task<ResponseBase<UsersModel>> GetMyData()
    {
        var currentUserId = await _httpContextAccessor.GetCurrentUserIdAsync();
        if (currentUserId.IsNullOrEmpty())
            return ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.UnauthorizedAccess, ResultEnum.Warning);

        var returnData = await _cache.GetByIdAsync(currentUserId);
        return returnData is null
            ? ResponseHelper.ErrorResponse<UsersModel>(ExceptionMessages.DataNotFound, ResultEnum.Warning)
            : returnData.SuccessResponse();
    }
    #endregion
}
