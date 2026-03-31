using FluentValidation;

using Microsoft.Extensions.DependencyInjection;
using OfferSampleProject.Domain.Users.Application.Cache;
using OfferSampleProject.Domain.Users.Libraries.Entities;
using OfferSampleProject.Domain.Users.Application.Cache.Abractions;
using OfferSampleProject.Domain.Users.Repositories.Abractions;
using OfferSampleProject.Domain.Users.Application.Services.Abractions;
using OfferSampleProject.Domain.Users.Application.Services;
using OfferSampleProject.Domain.Users.Repositories.Repositories;
using OfferSampleProject.Domain.Users.Repositories.Validators;

public static class UserDomainDependency
{
    public static void UserDomainDependencyRegister(this IServiceCollection services)
    {
        // Users
        services.AddScoped<IValidator<UsersEntity>, UsersValidator>();
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IUsersCache, UsersCache>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IProfileServices, ProfileServices>();
    }
}
