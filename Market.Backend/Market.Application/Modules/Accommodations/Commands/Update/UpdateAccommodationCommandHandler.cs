using FluentValidation.Results;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Reservations;

namespace Market.Application.Modules.Accommodations.Commands.Update;

public sealed class UpdateAccommodationCommandHandler(IAppDbContext db, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<UpdateAccommodationCommand>
{
    public async Task Handle(UpdateAccommodationCommand request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
        var listing = await db.Accommodations
            .Where(x => x.Id == request.Id && x.OwnerId == ownerId)
            .Include(x => x.Address)
            .Include(x => x.Amenities)
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Smještaj nije pronađen.");

        if (listing.PublicationStatus == AccommodationPublicationStatus.Archived)
            throw new MarketBusinessRuleException("accommodation.archived", "Arhivirani oglas se ne može uređivati.");

        if (request.CityId != listing.Address.CityId || request.Capacity < listing.Capacity)
            await ValidateReservationsAsync(listing, request, ct);

        await db.AccommodationHouseRules.Where(r => r.AccommodationId == listing.Id).LoadAsync(ct);
        var amenityIds = request.Amenities.Select(x => x.AmenityId).ToArray();
        if (amenityIds.Length > 0 && await db.Amenities.CountAsync(x =>
            amenityIds.Contains(x.Id) && !x.Category.IsDeleted, ct) != amenityIds.Length)
            throw new ValidationException([new ValidationFailure(nameof(request.Amenities), "Odabrani sadržaj nije dostupan.")]);

        await request.ApplyAsync(listing, db, ct);
        listing.Description = request.Description.Trim();
        listing.Address.Street = request.Street.Trim();
        listing.Address.StreetNumber = request.StreetNumber.Trim();
        listing.Address.PostalCode = Clean(request.PostalCode);
        listing.Address.ArrivalInstructions = Clean(request.ArrivalInstructions);

        UpdateAmenities(listing, request.Amenities);
        UpdateRules(listing, request.HouseRules);
        await db.SaveChangesAsync(ct);
    }

    private async Task ValidateReservationsAsync(AccommodationEntity listing, UpdateAccommodationCommand request, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var requiredCapacity = await db.Reservations
            .Where(r => r.AccommodationId == listing.Id && r.CheckOutDate > today &&
                (r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.AwaitingPayment))
            .MaxAsync(r => (int?)r.GuestCount, ct);

        if (requiredCapacity is null)
            return;

        var errors = new List<ValidationFailure>();
        if (request.CityId != listing.Address.CityId)
            errors.Add(new(nameof(request.CityId), "Grad se ne može promijeniti dok postoje tekuće ili buduće rezervacije koje su potvrđene ili čekaju uplatu."));
        if (request.Capacity < requiredCapacity.Value)
            errors.Add(new(nameof(request.Capacity), $"Za postojeće rezervacije potrebno je najmanje {requiredCapacity} mjesta."));
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private void UpdateAmenities(AccommodationEntity listing, List<AccommodationAmenityDto> selected)
    {
        var existing = listing.Amenities.ToDictionary(a => a.AmenityId);
        foreach (var item in selected)
        {
            if (!existing.Remove(item.AmenityId, out var amenity))
            {
                amenity = new AccommodationAmenityEntity { AmenityId = item.AmenityId };
                listing.Amenities.Add(amenity);
            }
            amenity.Quantity = item.Quantity;
            amenity.GuestNote = Clean(item.GuestNote);
        }
        db.AccommodationAmenities.RemoveRange(existing.Values);
    }

    private void UpdateRules(AccommodationEntity listing, List<AccommodationHouseRuleDto> selected)
    {
        var existing = listing.HouseRules.ToDictionary(r => r.RuleKind);
        foreach (var item in selected)
        {
            if (!existing.Remove(item.RuleKind, out var rule))
            {
                rule = new AccommodationHouseRuleEntity { RuleKind = item.RuleKind };
                listing.HouseRules.Add(rule);
            }
            rule.Decision = item.Decision;
            rule.GuestNote = Clean(item.GuestNote);
        }
        db.AccommodationHouseRules.RemoveRange(existing.Values);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
