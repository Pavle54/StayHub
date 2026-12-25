using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Queries;

public sealed record AccommodationLookupItem(int Id, string Name);
public sealed record AccommodationTypeItem(int Id, string Name, bool RequiresRoomNumber);

public sealed record AccommodationLookupsDto(
    IReadOnlyList<AccommodationLookupItem> Cities,
    IReadOnlyList<AccommodationTypeItem> AccommodationTypes);

public sealed record GetAccommodationLookupsQuery : IRequest<AccommodationLookupsDto>;

public sealed class GetAccommodationLookupsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAccommodationLookupsQuery, AccommodationLookupsDto>
{
    public async Task<AccommodationLookupsDto> Handle(GetAccommodationLookupsQuery request, CancellationToken ct)
    {
        var cities = await db.Cities.AsNoTracking()
            .OrderBy(city => city.Name).ThenBy(city => city.Id)
            .Select(city => new AccommodationLookupItem(city.Id, city.Name))
            .ToListAsync(ct);

        var types = await AccommodationTypeLookup.ListAsync(db, ct);
        return new AccommodationLookupsDto(cities, types);
    }
}

internal static class AccommodationTypeLookup
{
    public static Task<List<AccommodationTypeItem>> ListAsync(IAppDbContext db, CancellationToken ct)
        => db.AccommodationTypes.AsNoTracking()
            .OrderBy(type => type.Id)
            .Select(type => new AccommodationTypeItem(type.Id, type.Name, type.Id == AccommodationTypeEntity.HotelId))
            .ToListAsync(ct);
}
