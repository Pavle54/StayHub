namespace Market.Application.Modules.Accommodations.Queries;

public sealed record AccommodationLookupItem(int Id, string Name);

public sealed record AccommodationLookupsDto(
    IReadOnlyList<AccommodationLookupItem> Cities,
    IReadOnlyList<AccommodationLookupItem> AccommodationTypes);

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

        var types = await db.AccommodationTypes.AsNoTracking()
            .OrderBy(type => type.Name).ThenBy(type => type.Id)
            .Select(type => new AccommodationLookupItem(type.Id, type.Name))
            .ToListAsync(ct);

        return new AccommodationLookupsDto(cities, types);
    }
}
