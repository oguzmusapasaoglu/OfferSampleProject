using FluentValidation;

using Microsoft.Extensions.Logging;

using OfferSampleProject.Domain.Users.Repositories.Abractions;

using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Infrastructure.Mongo.Context;
using OfferSampleProject.Core.Infrastructure.Mongo.Repositories;

using System.Linq.Expressions;
using OfferSampleProject.Domain.Users.Libraries.Entities;

namespace OfferSampleProject.Domain.Users.Repositories.Repositories;

public class UsersRepository : MongoRepositoryBase<UsersEntity>, IUsersRepository
{
    private readonly IValidator<UsersEntity> _validator;
    private readonly ILogger<UsersRepository> _logger;

    public UsersRepository(IValidator<UsersEntity> validator, ILogger<UsersRepository> logger, MongoContext context, ILogger<MongoRepositoryBase<UsersEntity>> baseLogger)
        : base(context, baseLogger)
    {
        _validator = validator;
        _logger = logger;
    }

    public override async Task<ResponseBase<UsersEntity>> InsertOneAsync(UsersEntity entity, CancellationToken cancellationToken = default)
    {
        // 1. Validation
        var validationResult = await _validator.ValidateAsync(entity, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return ResponseHelper.ErrorResponse<UsersEntity>(errors);
        }

        // 2. Email uniqueness check (örnek)
        var existingUser = await GetSingleByFilter(x => x.EMail == entity.EMail, cancellationToken);
        if (existingUser != null)
        {
            _logger.LogWarning("User with email already exists. Email: {Email}", entity.EMail);
            return ResponseHelper.ErrorResponse<UsersEntity>("Bu e-posta adresi zaten kullanılıyor");
        }

        // 3. Base insert call
        var result = await base.InsertOneAsync(entity, cancellationToken);

        if (result.status == ResultEnum.Success)
        {
            _logger.LogInformation("User created successfully. Id: {Id}, Email: {Email}",
                entity.Id, entity.EMail);
        }
        else
        {
            _logger.LogError("User creation failed. Errors: {Errors}",
                string.Join(", ", result.messageList));
        }
        return result;
    }

    public override async Task<ResponseBase<UsersEntity>> UpdateOneAsync(UsersEntity entity, CancellationToken cancellationToken = default)
    {
        // Validation
        var validationResult = await _validator.ValidateAsync(entity, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return ResponseHelper.ErrorResponse<UsersEntity>(errors);
        }

        // Email uniqueness (exclude current user)
        var existingUser = await GetSingleByFilter(
            x => x.EMail == entity.EMail && x.Id != entity.Id,
            cancellationToken);

        if (existingUser != null)
        {
            _logger.LogWarning("Email already in use by another user. Email: {Email}", entity.EMail);
            return ResponseHelper.ErrorResponse<UsersEntity>("Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor");
        }

        var result = await base.UpdateOneAsync(entity, cancellationToken);

        if (result.status == ResultEnum.Success)
        {
            _logger.LogInformation("User updated successfully. Id: {Id}", entity.Id);
        }

        return result;
    }

    public async Task<UsersEntity?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            return await GetSingleByFilter(x => x.EMail == email, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting user by email. Email: {Email}", email);
            throw;
        }
    }

    public async Task<UsersEntity> UserLogin(string email)
    {
        try
        {
            var func = (Expression<Func<UsersEntity, bool>>)(x => x.EMail == email);
            var result = await GetSingleByFilter(func);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while logging");
            return null;
        }
    }
}