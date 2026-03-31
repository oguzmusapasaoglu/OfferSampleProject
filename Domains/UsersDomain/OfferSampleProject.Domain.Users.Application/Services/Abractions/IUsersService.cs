using OfferSampleProject.Core.Common.Interfaces;
using OfferSampleProject.Domain.Users.Libraries.Models;

namespace OfferSampleProject.Domain.Users.Application.Services.Abractions;

public interface IUsersService : ICreateAndUpdateServices<UsersModel, UsersCreateModel>,
    IQuerryServices<UsersModel, UsersFilterModel>, ISingleData<UsersModel, UsersFilterModel>
{
}