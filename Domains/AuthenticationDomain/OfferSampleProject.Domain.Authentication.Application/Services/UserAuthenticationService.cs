using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using OfferSampleProject.Domain.Authentication.Application.Models;
using OfferSampleProject.Domain.Authentication.Application.Services.Interfaces;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Communication.Email.Abstractions;
using OfferSampleProject.Core.Communication.Email.Models;
using OfferSampleProject.Core.Logging.Helper;
using OfferSampleProject.Domain.Users.Libraries.Other;
using OfferSampleProject.Core.Security.Abractions;
using OfferSampleProject.Domain.Users.Repositories.Abractions;

namespace OfferSampleProject.Domain.Authentication.Application.Services;

public class UserAuthenticationService : IUserAuthenticationService
{
    #region Constructor
    private readonly IUsersRepository _repository;
    private readonly ITokenGeneratorServices _tokenGeneratorServices;
    private readonly ILogger<UserAuthenticationService> _logger;
    private readonly IEmailServices _systemEmailSenderExtensions;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IWebHostEnvironment _env;

    public UserAuthenticationService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<UserAuthenticationService> logger,
        IUsersRepository repository,
        ITokenGeneratorServices tokenGeneratorServices,
        IEmailServices systemEmailSenderExtensions,
        IWebHostEnvironment env)
    {
        _repository = repository;
        _tokenGeneratorServices = tokenGeneratorServices;
        _logger = logger;
        _systemEmailSenderExtensions = systemEmailSenderExtensions;
        _httpContextAccessor = httpContextAccessor;
        _env = env;
    }
    #endregion

    public async Task<ResponseBase<UserLoginResponseModel>> UserLogin(UserLoginRequestModel request)
    {
        try
        {
            var context = _httpContextAccessor.HttpContext;
            var domain = context.Request.Host;

            var response = await _repository.UserLogin(request.Email);
            if (response is not null)
            {
                var hashPass = PasswordHelper.HashPassword(request.Password);
                if (hashPass != response.PasswordHash || response.ActivationStatus != ActivationStatusEnum.Active)
                    return ResponseHelper.ErrorResponse<UserLoginResponseModel>(ExceptionMessages.LoginError);

                var tokens = await _tokenGeneratorServices.GenerateToken(response.Id, response.EMail, response.UserRole);

                // Refresh token'ı cookie'ye ekle
                context.Response.Cookies.Append("refreshToken", tokens.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = !_env.IsDevelopment(), //Development'ta false, Production'da true
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.UtcNow.AddDays(7), //Cookie'nin geçerlilik süresi
                    Path = "/",
                    Domain = domain.Host
                });

                return (new UserLoginResponseModel
                {
                    Id = response.Id,
                    ActivationStatus = response.ActivationStatus,
                    AccessToken = tokens.AccessToken
                }).SuccessResponse();
            }
            return ResponseHelper.ErrorResponse<UserLoginResponseModel>(ExceptionMessages.LoginError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ResponseHelper.ErrorResponse<UserLoginResponseModel>(ExceptionMessages.LoginError);
        }
    }
    public async Task<ResponseBase<RefreshTokenResponseModel>> RefreshToken()
    {
        try
        {
            var context = _httpContextAccessor.HttpContext;
            var httpRequest = context.Request;
            var httpResponse = context.Response;
            var refreshToken = httpRequest.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
                return ResponseHelper.ErrorResponse<RefreshTokenResponseModel>(ExceptionMessages.RefreshTokenNotFoundError);

            var result = await _tokenGeneratorServices.RenewAccessToken(refreshToken);
            if (result.status != ResultEnum.Success)
                return ResponseHelper.ErrorResponse<RefreshTokenResponseModel>(result.messageList.First());

            // Yeni refresh token'ı cookie'ye ekle
            httpResponse.Cookies.Append("refreshToken", result.result.data.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.result.data.RefreshTokenExpiresAt
            });
            return new RefreshTokenResponseModel
            {
                AccessTokenExpiresAt = result.result.data.AccessTokenExpiresAt,
                AccessToken = result.result.data.AccessToken,
                RefreshToken = result.result.data.RefreshToken,
                RefreshTokenExpiresAt = result.result.data.RefreshTokenExpiresAt
            }.SuccessResponse();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return ResponseHelper.ErrorResponse<RefreshTokenResponseModel>(ExceptionMessages.LoginError);
        }
    }
    public async Task<(string Message, bool IsSuccess)> UserPasswordReset(string eMail)
    {
        try
        {
            var entity = await _repository.GetByEmailAsync(eMail);
            if (entity == null)
                return (ExceptionMessages.LoginError, false);
            var userPassword = PasswordHelper.GeneratePassword();
            var emailData = new SystemMailSenderModel
            {
                EmailTo = entity.EMail,
                EmailToName = entity.NameSurname, // Assuming the email is used as the name here
                EmailSubject = "Teklif Platformu – Şifre Sıfırlama",
                EmailBody = $"Sayın {entity.NameSurname},\n\nŞifreniz başarıyla sıfırlanmıştır.\n\nYeni giriş bilgileriniz:" +
                $"\n\nE-posta : {entity.EMail}\nŞifre   : \"{userPassword}\"\n\nGüvenliğiniz için ilk girişinizde şifrenizi değiştirmenizi öneririz." +
                $"\n\nGiriş yapmak için: http://teklif.com/login\n\nSaygılarımızla"
            };
            _systemEmailSenderExtensions.SendSystemEmail(emailData, CancellationToken.None).FireAndForget(_logger);
            entity.PasswordHash = PasswordHelper.HashPassword(userPassword);
            entity.ApprovalStatus = ApprovalStatusEnum.WaitingNewPassword;
            var response = await _repository.UpdateOneAsync(entity, CancellationToken.None);
            return response.status == ResultEnum.Success
                ? ("Yeni şifreniz e-posta adresinize gnderilmiştir..", true)
                : (ExceptionMessages.ProcessFailedResult, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return (ExceptionMessages.ProcessFailedResult, false);
        }
    }
    public async Task<(string Message, bool IsSuccess)> UserPasswordChange(UserPasswordChangeModel model)
    {
        try
        {
            var entity = await _repository.GetSingleById(model.UserId);
            if (entity == null)
                return (ExceptionMessages.LoginError, false);
            var oldPassHash = PasswordHelper.HashPassword(model.OldPassword);
            if (oldPassHash.IsMatchIgnoreCase(entity.PasswordHash))
                return (ExceptionMessages.IncorrectOldPassword, false);

            entity.PasswordHash = PasswordHelper.HashPassword(model.NewPassword);
            entity.ApprovalStatus = ApprovalStatusEnum.Approved;
            var response = await _repository.UpdateOneAsync(entity, CancellationToken.None);
            return response.status == ResultEnum.Success
                ? ("Şifreniz güncellenmiştir!", true)
                : (ExceptionMessages.ProcessFailedResult, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return (ExceptionMessages.ProcessFailedResult, false);
        }
    }
    public async Task<ResponseBase<UserLoginInfoModel>> GetLoggedUserInfo(HttpRequest httpRequest)
    {
        try
        {
            var userId = await TokenValidationExtension.GetCurrentUserIdAsync(httpRequest);
            if (userId.IsNullOrEmpty())
                return ResponseHelper.ErrorResponse<UserLoginInfoModel>(ExceptionMessages.TokenException);

            var userData = await _repository.GetSingleById(userId);
            if (userData == null)
                return ResponseHelper.ErrorResponse<UserLoginInfoModel>(ExceptionMessages.TokenException);

            return new UserLoginInfoModel
            {
                Id = userData.Id,
                ActivationStatus = userData.ActivationStatus,
                ApprovalStatusValue = userData.ApprovalStatus,
                UserRoleValue = userData.UserRole,
                Email = userData.EMail,
                NameSurname = userData.NameSurname
            }.SuccessResponse();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return null;
        }
    }
}
