using FluentValidation;

using OfferSampleProject.Domain.Offer.Libraries.Entities;

namespace OfferSampleProject.Domain.Offer.Repositories.Validators;
public class OfferValidator : AbstractValidator<OfferEntity>
{
    public OfferValidator()
    {
        RuleFor(x => x.QuotationNo)
            .NotEmpty().WithMessage("Teklif Adı zorunludur")
            .MaximumLength(250).WithMessage("Teklif adı en fazla 250 karakter olabilir");

        RuleFor(x => x.QuotationDate)
            .NotEmpty().WithMessage("Teklif tarihi zorunludur");

        RuleFor(x => x.ValidUntil)
            .NotEmpty().WithMessage("Geçerlilik tarihi zorunludur")
            .GreaterThan(x => x.QuotationDate)
            .WithMessage("Geçerlilik tarihi, teklif tarihinden sonra olmalıdır");

        RuleFor(x => x.Currency)
            .IsInEnum().WithMessage("Geçerli bir para birimi seçiniz");

        RuleFor(x => x.QuotationStatus)
            .IsInEnum().WithMessage("Geçerli bir teklif durumu seçiniz");

        RuleFor(x => x.Customer)
            .NotNull().WithMessage("Müşteri bilgisi zorunludur");

        RuleFor(x => x.Pricing)
            .NotNull().WithMessage("Fiyat bilgisi zorunludur");

        RuleFor(x => x.PaymentTerms)
            .NotNull().WithMessage("Ödeme şartları zorunludur");

        RuleFor(x => x.Delivery)
            .NotNull().WithMessage("Teslimat bilgisi zorunludur");

        RuleFor(x => x.Warranty)
            .NotNull().WithMessage("Garanti bilgisi zorunludur");
    }
}
