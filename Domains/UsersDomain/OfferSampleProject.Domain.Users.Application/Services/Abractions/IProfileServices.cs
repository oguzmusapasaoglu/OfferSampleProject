using Microsoft.AspNetCore.JsonPatch;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Domain.Users.Libraries.Models;

namespace OfferSampleProject.Domain.Users.Application.Services.Abractions;

public interface IProfileServices
{
    Task<ResponseBase<UsersModel>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<UsersModel> request);
    Task<ResponseBase<UsersModel>> GetMyData();
}