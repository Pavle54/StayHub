using FluentValidation.Results;
using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands;

public abstract class AccommodationInput
{
    public string Name { get; init; } = string.Empty;
    public int CityId { get; init; }
    public int AccommodationTypeId { get; init; }
    public string? RoomNumber { get; init; }
    public int Capacity { get; init; }
    public decimal BaseNightlyPrice { get; init; }

    internal async Task ApplyAsync(AccommodationEntity listing, IAppDbContext db, CancellationToken ct)
    {
        var ownerId = listing.OwnerId;
        if (!await db.Cities.AnyAsync(city => city.Id == CityId, ct))
            throw new ValidationException([new ValidationFailure(nameof(CityId), "Odabrani grad nije dostupan.")]);

        if (!await db.AccommodationTypes.AnyAsync(type => type.Id == AccommodationTypeId, ct))
            throw new ValidationException([new ValidationFailure(nameof(AccommodationTypeId), "Odabrana vrsta smještaja nije dostupna.")]);

        var name = Name.Trim();
        var roomNumber = RoomNumber?.Trim();
        if (roomNumber != null && await db.Accommodations.AnyAsync(x =>
            x.OwnerId == ownerId && x.Id != listing.Id && x.Address.CityId == CityId &&
            x.Name == name && x.RoomNumber == roomNumber, ct))
            throw new ValidationException([new ValidationFailure(nameof(RoomNumber), "Već imaš oglas za ovu sobu u istom hotelu.")]);

        listing.Name = name;
        listing.RoomNumber = roomNumber;
        listing.AccommodationTypeId = AccommodationTypeId;
        listing.Capacity = Capacity;
        listing.BaseNightlyPrice = BaseNightlyPrice;
        listing.Address.CityId = CityId;
    }
}

public abstract class AccommodationInputValidator<T> : AbstractValidator<T> where T : AccommodationInput
{
    protected AccommodationInputValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv smještaja je obavezan.")
            .MaximumLength(AccommodationEntity.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {AccommodationEntity.NameMaxLength} znakova.");

        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Odaberi grad.");
        RuleFor(x => x.AccommodationTypeId).GreaterThan(0).WithMessage("Odaberi vrstu smještaja.");
        When(x => x.AccommodationTypeId == AccommodationTypeEntity.HotelId, () =>
        {
            RuleFor(x => x.RoomNumber)
                .NotEmpty().WithMessage("Unesi oznaku jedne hotelske sobe.")
                .MaximumLength(AccommodationEntity.RoomNumberMaxLength)
                .WithMessage($"Oznaka sobe može imati najviše {AccommodationEntity.RoomNumberMaxLength} znakova.");
        }).Otherwise(() =>
        {
            RuleFor(x => x.RoomNumber).Null().WithMessage("Oznaka sobe je dozvoljena samo za hotel.");
        });
        RuleFor(x => x.Capacity).GreaterThan(0).WithMessage("Kapacitet mora biti najmanje jedan gost.");
        RuleFor(x => x.BaseNightlyPrice)
            .GreaterThan(0).WithMessage("Cijena po noći mora biti veća od nule.")
            .PrecisionScale(18, 2, true).WithMessage("Cijena može imati najviše 16 cijelih i dvije decimalne cifre.");
    }
}
