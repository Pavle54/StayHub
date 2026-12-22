namespace Market.Application.Modules.Accommodations.Queries;

public sealed record AccommodationLookupsDto(
    IReadOnlyList<AccommodationLookupItem> Cities,
    IReadOnlyList<AccommodationLookupItem> AccommodationTypes);

public sealed record GetAccommodationLookupsQuery : IRequest<AccommodationLookupsDto>;

public sealed class GetAccommodationLookupsQueryHandler(IAppDbContext db, IAccommodationCityCatalog? cityCatalog = null)
    : IRequestHandler<GetAccommodationLookupsQuery, AccommodationLookupsDto>
{
    public async Task<AccommodationLookupsDto> Handle(GetAccommodationLookupsQuery request, CancellationToken ct)
    {
        IReadOnlyList<AccommodationLookupItem> cities =
            cityCatalog is null ? [] : await cityCatalog.ListCitiesAsync(ct);

        var types = await db.AccommodationTypes.AsNoTracking()
            .OrderBy(type => type.Name).ThenBy(type => type.Id)
            .Select(type => new AccommodationLookupItem(type.Id, type.Name))
            .ToListAsync(ct);

        return new AccommodationLookupsDto(cities, types);
    }
}
