using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using OfferSampleProject.Core.Security.Abractions;
using OfferSampleProject.Core.Security.Cache.Abractions;
using OfferSampleProject.Core.Security.Models;
using OfferSampleProject.Core.Security.Other;

using OfferSampleProject.Core.Common.Configuration;
using OfferSampleProject.Core.Logging.Helper;

using System.IdentityModel.Tokens.Jwt;

namespace OfferSampleProject.Core.Security.Services;

public sealed class TokenValidationService : ITokenValidationService
{
    private readonly ITokenSessionCache _sessionCache;
    private readonly ILogger<TokenValidationService> _logger;
    private readonly IRsaKeyProvider _keys;
    private readonly JwtConfigModel _jwtConfig;

    private static readonly JwtSecurityTokenHandler Handler = new();

    public TokenValidationService(
        ITokenSessionCache sessionCache,
        ILogger<TokenValidationService> logger,
        IRsaKeyProvider keyProvider)
    {
        _sessionCache = sessionCache;
        _logger = logger;
        _keys = keyProvider;
        _jwtConfig = ConfigurationHelper.GetConfig<JwtConfigModel>(JwtConfigModel.SectionName);
    }

    // ----------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------

    /// <summary>
    /// OPAQUE-FIRST validation
    /// 1. Header (case-sensitive)
    /// 2. Redis session lookup
    /// 3. TTL check
    /// 4. JWT crypto validation
    /// </summary>
    public async Task<string> ValidateToken(
        HttpRequest request,
        string tokenHeaderKey = "Authorization")
    {
        var accessToken = GetCurrentToken(request, tokenHeaderKey);
        if (string.IsNullOrEmpty(accessToken))
            return ExceptionMessages.DataNotFound;

        var session = await _sessionCache.GetByAccessTokenAsync(accessToken);
        if (session is null)
            return ExceptionMessages.TokenException;

        if (session.AccessTokenExpiresAt <= DateTime.UtcNow)
            return ExceptionMessages.AccessTokenExpiredError;

        return ValidateJwtToken(accessToken);
    }

    public async Task<UserSecurityContext?> ValidateAndResolveAsync(
        HttpRequest request,
        string tokenHeaderKey = "Authorization")
    {
        try
        {
            var accessToken = GetCurrentToken(request, tokenHeaderKey);
            if (string.IsNullOrEmpty(accessToken))
                return null;

            var jwtResult = ValidateJwtToken(accessToken);
            if (!string.IsNullOrEmpty(jwtResult))
                return null;

            var session = await _sessionCache.GetByAccessTokenAsync(accessToken);
            if (session is null)
                return null;

            if (session.AccessTokenExpiresAt <= DateTime.UtcNow)
                return null;

            return new UserSecurityContext
            {
                SessionId = session.SessionId,
                UserId = session.UserId,
                UserEmail = session.UserEmail,
                UserRoleData = (UserRoleEnum)session.UserRoleValue
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ValidateAndResolveAsync failed");
            return null;
        }
    }

    // ----------------------------------------------------
    // HEADER PARSING (CASE-SENSITIVE)
    // ----------------------------------------------------

    public string GetCurrentToken(
        HttpRequest request,
        string tokenHeaderKey = "Authorization")
    {
        // ⚠️ Bilinçli olarak case-sensitive
        if (!request.Headers.ContainsKey(tokenHeaderKey))
            return string.Empty;

        var headerValue = request.Headers[tokenHeaderKey].ToString();

        // Bearer prefix de case-sensitive
        if (!headerValue.StartsWith("Bearer ", StringComparison.Ordinal))
            return string.Empty;

        return headerValue.Substring("Bearer ".Length).Trim();
    }

    // ----------------------------------------------------
    // JWT VALIDATION
    // ----------------------------------------------------

    private string ValidateJwtToken(string token)
    {
        try
        {
            SecurityToken security;
            Handler.ValidateToken(token, GetValidationParams(), out security);
            return string.Empty;
        }
        catch (SecurityTokenExpiredException)
        {
            return ExceptionMessages.AccessTokenExpiredError;
        }
        catch (SecurityTokenException)
        {
            return ExceptionMessages.TokenValidationFailed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "JWT validation failed");
            return ExceptionMessages.ProcessFailedResult;
        }
    }

    private TokenValidationParameters GetValidationParams() =>
        new()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _keys.PublicKey,

            ValidateIssuer = true,
            ValidIssuer = _jwtConfig.Issuer,

            ValidateAudience = true,
            ValidAudience = _jwtConfig.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2)
        };
}