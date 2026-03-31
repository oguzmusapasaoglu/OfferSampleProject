using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Configuration;
using OfferSampleProject.Core.Common.Helper;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using OfferSampleProject.Core.Logging.Helper;
using OfferSampleProject.Core.Security.Models;
using OfferSampleProject.Core.Security.Abractions;
using OfferSampleProject.Core.Security.Other;
using OfferSampleProject.Core.Security.Cache.Abractions;

namespace OfferSampleProject.Core.Security.Services;

public sealed class TokenGeneratorServices : ITokenGeneratorServices
{
    private readonly ITokenSessionCache _sessionCache;
    private readonly IRsaKeyProvider _rsaKeys;
    private readonly JwtConfigModel _jwtConfig;
    private readonly ILogger<TokenGeneratorServices> _logger;

    private static readonly JwtSecurityTokenHandler Handler = new();

    public TokenGeneratorServices(
        ITokenSessionCache sessionCache,
        ITokenValidationService validationService,
        IRsaKeyProvider rsaKeys,
        ILogger<TokenGeneratorServices> logger)
    {
        _sessionCache = sessionCache;
        _rsaKeys = rsaKeys;
        _logger = logger;
        _jwtConfig = ConfigurationHelper.GetConfig<JwtConfigModel>(JwtConfigModel.SectionName);
    }

    // ------------------------------------------------------------------
    // TOKEN GENERATE
    // ------------------------------------------------------------------
    public async Task<RenewAccessTokenModel> GenerateToken(string userId, string userMail, UserRoleEnum userRoleValue)
    {
        var now = DateTime.UtcNow;

        var accessExp = now.AddHours(_jwtConfig.AccessTokenExpirationHour);
        var refreshExp = now.AddDays(_jwtConfig.RefreshTokenExpirationDay);

        var session = new OpaqueSessionModel
        {
            SessionId = Guid.NewGuid().ToString("N"),
            UserId = userId,
            UserEmail = userMail,
            UserRoleValue = (int)userRoleValue,
            CreatedAt = now,
            AccessTokenExpiresAt = accessExp,
            RefreshTokenExpiresAt = refreshExp
        };

        var accessToken = CreateJwt("access", accessExp);
        var refreshToken = CreateJwt("refresh", refreshExp);

        // 🔐 STORE SESSION
        await _sessionCache.StoreSessionAsync(session);

        // 🔗 BIND TOKENS
        await _sessionCache.BindAccessTokenAsync(accessToken, session.SessionId);
        await _sessionCache.BindRefreshTokenAsync(refreshToken, session.SessionId);

        return new RenewAccessTokenModel
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessExp,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshExp
        };
    }

    // ------------------------------------------------------------------
    // TOKEN RENEW
    // ------------------------------------------------------------------
    public async Task<ResponseBase<RenewAccessTokenModel>> RenewAccessToken(string refreshToken)
    {
        try
        {
            // 🔐 Refresh → Session
            var session = await _sessionCache.GetByRefreshTokenAsync(refreshToken);
            if (session is null)
                return ResponseHelper.ErrorResponse<RenewAccessTokenModel>(
                    ExceptionMessages.TokenException);

            var now = DateTime.UtcNow;

            if (session.RefreshTokenExpiresAt <= now)
                return ResponseHelper.ErrorResponse<RenewAccessTokenModel>(
                    ExceptionMessages.RefreshTokenExpiredError);

            // ⛔ Blacklist old refresh
            await _sessionCache.BlacklistRefreshTokenAsync(
                refreshToken,
                session.RefreshTokenExpiresAt - now);

            // 🔄 SESSION ROTATE
            var newAccessExp = now.AddHours(_jwtConfig.AccessTokenExpirationHour);
            var newRefreshExp = now.AddDays(_jwtConfig.RefreshTokenExpirationDay);

            session.AccessTokenExpiresAt = newAccessExp;
            session.RefreshTokenExpiresAt = newRefreshExp;

            var newAccessToken = CreateJwt("access", newAccessExp);
            var newRefreshToken = CreateJwt("refresh", newRefreshExp);

            await _sessionCache.StoreSessionAsync(session);
            await _sessionCache.BindAccessTokenAsync(newAccessToken, session.SessionId);
            await _sessionCache.BindRefreshTokenAsync(newRefreshToken, session.SessionId);

            return ResponseHelper.SuccessResponse(new RenewAccessTokenModel
            {
                AccessToken = newAccessToken,
                AccessTokenExpiresAt = newAccessExp,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAt = newRefreshExp
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RenewAccessTokenForCompany failed");
            return ResponseHelper.ErrorResponse<RenewAccessTokenModel>(
                ExceptionMessages.ProcessFailedResult);
        }
    }

    // ------------------------------------------------------------------
    // JWT (OPAQUE CARRIER)
    // ------------------------------------------------------------------
    private string CreateJwt(string tokenType, DateTime expiresAt)
    {
        var claims = new[]
        {
        new Claim("token_type", tokenType),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
    };

        var credentials = new SigningCredentials(
            _rsaKeys.PrivateKey,
            SecurityAlgorithms.RsaSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return Handler.WriteToken(token);
    }
}