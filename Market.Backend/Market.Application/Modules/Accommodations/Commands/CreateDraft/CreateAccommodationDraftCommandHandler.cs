using FluentValidation.Results;
using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands.CreateDraft;

public sealed class CreateAccommodationDraftCommandHandler(
    IAppDbContext db,
    IAppCurrentUser currentUser)
    : IRequestHandler<CreateAccommodationDraftCommand, int>
{
    public async Task<int> Handle(CreateAccommodationDraftCommand request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        if (!await db.Cities.AnyAsync(city => city.Id == request.CityId, ct))
            throw new ValidationException([new ValidationFailure(nameof(request.CityId), "Odabrani grad nije dostupan.")]);

        if (!await db.AccommodationTypes.AnyAsync(type => type.Id == request.AccommodationTypeId, ct))
            throw new ValidationException([new ValidationFailure(nameof(request.AccommodationTypeId), "Odabrana vrsta smještaja nije dostupna.")]);

        var name = request.Name.Trim();
        var roomNumber = request.RoomNumber?.Trim();
        if (roomNumber != null && await db.Accommodations.AnyAsync(x =>
            x.OwnerId == ownerId && x.Address.CityId == request.CityId &&
            x.Name == name && x.RoomNumber == roomNumber, ct))
            throw new ValidationException([new ValidationFailure(nameof(request.RoomNumber), "Već imaš oglas za ovu sobu u istom hotelu.")]);

        var accommodation = new AccommodationEntity
        {
            OwnerId = ownerId,
            Name = name,
            RoomNumber = roomNumber,
            AccommodationTypeId = request.AccommodationTypeId,
            Capacity = request.Capacity,
            BaseNightlyPrice = request.BaseNightlyPrice,
            Address = new AccommodationAddressEntity { CityId = request.CityId }
        };

        db.Accommodations.Add(accommodation);
        await db.SaveChangesAsync(ct);

        return accommodation.Id;
    }
}
