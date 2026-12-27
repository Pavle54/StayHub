using Market.Domain.Entities.Accommodations;
using Address = Market.Domain.Entities.Accommodations.AccommodationAddressEntity.Constraints;

namespace Market.Application.Modules.Accommodations.Commands.Update;

public sealed class UpdateAccommodationCommandValidator : AccommodationInputValidator<UpdateAccommodationCommand>
{
    public UpdateAccommodationCommandValidator()
    {
        RuleFor(x => x.Description).NotEmpty().WithMessage("Unesi opis smještaja.")
            .MaximumLength(AccommodationEntity.DescriptionMaxLength).WithMessage("Opis je predug.");
        RuleFor(x => x.Street).NotEmpty().WithMessage("Unesi naziv ulice.")
            .MaximumLength(Address.StreetMaxLength).WithMessage("Naziv ulice je predug.");
        RuleFor(x => x.StreetNumber).NotEmpty().WithMessage("Unesi kućni broj ili oznaku bb.")
            .MaximumLength(Address.StreetNumberMaxLength).WithMessage("Kućni broj je predug.");
        RuleFor(x => x.PostalCode).MaximumLength(Address.PostalCodeMaxLength).WithMessage("Poštanski broj je predug.");
        RuleFor(x => x.ArrivalInstructions).MaximumLength(Address.InstructionsMaxLength).WithMessage("Upute za dolazak su preduge.");

        RuleFor(x => x.Amenities).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Pošalji listu sadržaja.")
            .Must(items => items.All(a => a != null) && items.DistinctBy(a => a.AmenityId).Count() == items.Count)
            .WithMessage("Svaki sadržaj odaberi najviše jednom.");
        RuleForEach(x => x.Amenities).ChildRules(item =>
        {
            item.RuleFor(a => a.AmenityId).GreaterThan(0).WithMessage("Odaberi sadržaj.");
            item.RuleFor(a => a.Quantity).GreaterThan(0).WithMessage("Količina mora biti pozitivan cijeli broj.");
            item.RuleFor(a => a.GuestNote).MaximumLength(AccommodationAmenityEntity.NoteMaxLength)
                .WithMessage("Napomena o sadržaju je preduga.");
        });

        RuleFor(x => x.HouseRules).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Pošalji listu pravila.")
            .Must(items => items.All(r => r != null) && items.DistinctBy(r => r.RuleKind).Count() == items.Count)
            .WithMessage("Za svaku kategoriju zadaj samo jedno pravilo.");
        RuleForEach(x => x.HouseRules).ChildRules(item =>
        {
            item.RuleFor(r => r.RuleKind).IsInEnum().WithMessage("Odaberi kategoriju pravila.");
            item.RuleFor(r => r.Decision).IsInEnum().WithMessage("Odaberi odluku za pravilo.");
            item.RuleFor(r => r.GuestNote).MaximumLength(AccommodationHouseRuleEntity.NoteMaxLength)
                .WithMessage("Napomena uz pravilo je preduga.");
        });
    }
}
