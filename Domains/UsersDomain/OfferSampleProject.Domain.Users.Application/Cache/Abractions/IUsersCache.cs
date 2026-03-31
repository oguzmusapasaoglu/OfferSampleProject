using OfferSampleProject.Core.Infrastructure.Cache.Abstractions;
using OfferSampleProject.Domain.Users.Libraries.Models;

namespace OfferSampleProject.Domain.Users.Application.Cache.Abractions;

public interface IUsersCache : IBaseCacheService<UsersModel>
{
}