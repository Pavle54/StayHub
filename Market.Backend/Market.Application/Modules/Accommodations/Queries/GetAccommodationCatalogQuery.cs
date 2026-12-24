namespace Market.Application.Modules.Accommodations.Queries;

public sealed record AmenityDto(int Id, string Name, int CategoryId, string CategoryName);

public sealed record AccommodationCatalogDto(
    IReadOnlyList<AccommodationTypeItem> AccommodationTypes,
    IReadOnlyList<AmenityDto> Amenities);

public sealed record GetAccommodationCatalogQuery : IRequest<AccommodationCatalogDto>;

public sealed class GetAccommodationCatalogQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAccommodationCatalogQuery, AccommodationCatalogDto>
{
    public async Task<AccommodationCatalogDto> Handle(GetAccommodationCatalogQuery request, CancellationToken ct)
    {
        var types = await AccommodationTypeLookup.ListAsync(db, ct);
        var amenities = await db.Amenities.AsNoTracking()
            .OrderBy(x => x.Category.Name).ThenBy(x => x.Name).ThenBy(x => x.Id)
            .Select(x => new AmenityDto(x.Id, x.Name, x.CategoryId, x.Category.Name))
            .ToListAsync(ct);

        return new AccommodationCatalogDto(types, amenities);
    }
}
