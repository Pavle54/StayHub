using FluentValidation.Results;
using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands.CreateDraft;

public sealed class CreateAccommodationDraftCommandHandler(
    IAppDbContext db,
    IAppCurrentUser currentUser,
    IAccommodationCityCatalog? cityCatalog = null)
    : IRequestHandler<CreateAccommodationDraftCommand, int>
{
    public async Task<int> Handle(CreateAccommodationDraftCommand request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        if (cityCatalog is null)
            throw new ValidationException([new ValidationFailure(nameof(request.CityId), "Katalog gradova trenutno nije dostupan.")]);

        if (!await cityCatalog.ContainsCityAsync(request.CityId, ct))
            throw new ValidationException([new ValidationFailure(nameof(request.CityId), "Odabrani grad nije dostupan.")]);

        if (!await db.AccommodationTypes.AnyAsync(type => type.Id == request.AccommodationTypeId, ct))
            throw new ValidationException([new ValidationFailure(nameof(request.AccommodationTypeId), "Odabrana vrsta smještaja nije dostupna.")]);

        var accommodation = new AccommodationEntity
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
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
