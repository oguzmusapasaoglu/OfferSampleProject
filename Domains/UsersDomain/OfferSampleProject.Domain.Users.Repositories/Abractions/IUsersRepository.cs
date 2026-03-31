using OfferSampleProject.Core.Infrastructure.Mongo.Abstractions;
using OfferSampleProject.Domain.Users.Libraries.Entities;

namespace OfferSampleProject.Domain.Users.Repositories.Abractions;

public interface IUsersRepository : IMongoRepository<UsersEntity>
{
    Task<UsersEntity?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UsersEntity> UserLogin(string email);
}