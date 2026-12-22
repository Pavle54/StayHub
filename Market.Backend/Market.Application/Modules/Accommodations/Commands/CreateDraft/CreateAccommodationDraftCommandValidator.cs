using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands.CreateDraft;

public sealed class CreateAccommodationDraftCommandValidator : AbstractValidator<CreateAccommodationDraftCommand>
{
    public CreateAccommodationDraftCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv smještaja je obavezan.")
            .MaximumLength(AccommodationEntity.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {AccommodationEntity.NameMaxLength} znakova.");

        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Odaberi grad.");
        RuleFor(x => x.AccommodationTypeId).GreaterThan(0).WithMessage("Odaberi vrstu smještaja.");
        RuleFor(x => x.Capacity).GreaterThan(0).WithMessage("Kapacitet mora biti najmanje jedan gost.");
        RuleFor(x => x.BaseNightlyPrice)
            .GreaterThan(0).WithMessage("Cijena po noći mora biti veća od nule.")
            .PrecisionScale(18, 2, true).WithMessage("Cijena može imati najviše 16 cijelih i dvije decimalne cifre.");
    }
}
