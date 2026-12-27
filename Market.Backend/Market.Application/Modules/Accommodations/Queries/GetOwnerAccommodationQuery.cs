using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Queries;

public sealed record OwnerAccommodationDetailsDto(
    int Id, string Name, int CityId, int AccommodationTypeId, string AccommodationTypeName,
    string? RoomNumber, int Capacity, decimal BaseNightlyPrice,
    [property: JsonConverter(typeof(JsonStringEnumConverter<AccommodationPublicationStatus>))]
    AccommodationPublicationStatus PublicationStatus,
    string? Description, string? Street, string? StreetNumber, string? PostalCode, string? ArrivalInstructions,
    IReadOnlyList<AccommodationAmenityDto> Amenities,
    IReadOnlyList<AccommodationHouseRuleDto> HouseRules);

public sealed record GetOwnerAccommodationQuery(int Id) : IRequest<OwnerAccommodationDetailsDto>;

public sealed class GetOwnerAccommodationQueryHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<GetOwnerAccommodationQuery, OwnerAccommodationDetailsDto>
{
    public async Task<OwnerAccommodationDetailsDto> Handle(GetOwnerAccommodationQuery request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        return await db.Accommodations.AsNoTracking()
            .Where(accommodation => accommodation.Id == request.Id && accommodation.OwnerId == ownerId)
            .Select(x => new OwnerAccommodationDetailsDto(
                x.Id, x.Name, x.Address.CityId, x.AccommodationTypeId, x.AccommodationType.Name,
                x.RoomNumber, x.Capacity, x.BaseNightlyPrice, x.PublicationStatus,
                x.Description, x.Address.Street, x.Address.StreetNumber, x.Address.PostalCode,
                x.Address.ArrivalInstructions,
                x.Amenities.Where(a => !a.Amenity.IsDeleted && !a.Amenity.Category.IsDeleted)
                    .OrderBy(a => a.AmenityId)
                    .Select(a => new AccommodationAmenityDto(a.AmenityId, a.Quantity, a.GuestNote)).ToList(),
                x.HouseRules.OrderBy(r => r.RuleKind)
                    .Select(r => new AccommodationHouseRuleDto(r.RuleKind, r.Decision, r.GuestNote)).ToList()))
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Smještaj nije pronađen.");
    }
}
