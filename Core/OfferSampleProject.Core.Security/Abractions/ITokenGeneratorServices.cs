using OfferSampleProject.Core.Security.Models;
using OfferSampleProject.Core.Security.Other;

using OfferSampleProject.Core.Common.Base;

namespace OfferSampleProject.Core.Security.Abractions;

public interface ITokenGeneratorServices
{
    Task<RenewAccessTokenModel> GenerateToken(string userId, string userMail, UserRoleEnum userRoleValue);
    Task<ResponseBase<RenewAccessTokenModel>> RenewAccessToken(string refreshToken);
}