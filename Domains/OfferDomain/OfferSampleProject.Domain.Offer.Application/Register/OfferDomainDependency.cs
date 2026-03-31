using FluentValidation;

using Microsoft.Extensions.DependencyInjection;

using OfferSampleProject.Domain.Offer.Application.Cache;
using OfferSampleProject.Domain.Offer.Application.Cache.Abractions;
using OfferSampleProject.Domain.Offer.Application.Services;
using OfferSampleProject.Domain.Offer.Application.Services.Abractions;
using OfferSampleProject.Domain.Offer.Libraries.Entities;
using OfferSampleProject.Domain.Offer.Repositories.Abractions;
using OfferSampleProject.Domain.Offer.Repositories.Repositories;
using OfferSampleProject.Domain.Offer.Repositories.Validators;

public static class OfferDomainDependency
{
    public static void OfferDomainDependencyRegister(this IServiceCollection services)
    {
        // Offer
        services.AddScoped<IValidator<OfferEntity>, OfferValidator>();
        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<IOfferCache, OfferCache>();
        services.AddScoped<IOfferService, OfferService>();
    }
}
