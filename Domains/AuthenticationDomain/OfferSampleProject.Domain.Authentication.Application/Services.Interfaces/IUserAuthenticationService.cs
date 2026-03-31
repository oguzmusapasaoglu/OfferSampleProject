using Microsoft.AspNetCore.Http;

using OfferSampleProject.Domain.Authentication.Application.Models;

using OfferSampleProject.Core.Common.Base;

namespace OfferSampleProject.Domain.Authentication.Application.Services.Interfaces;

public interface IUserAuthenticationService
{
    Task<ResponseBase<UserLoginResponseModel>> UserLogin(UserLoginRequestModel request);
    Task<ResponseBase<RefreshTokenResponseModel>> RefreshToken();
    Task<(string Message, bool IsSuccess)> UserPasswordReset(string eMail);
    Task<(string Message, bool IsSuccess)> UserPasswordChange(UserPasswordChangeModel model);
    Task<ResponseBase<UserLoginInfoModel>> GetLoggedUserInfo(HttpRequest httpRequest);
}