using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Queries;

public sealed class ListOwnerAccommodationsQuery : BasePagedQuery<OwnerAccommodationDto>
{
    public string? Search { get; init; }
    public int? CityId { get; init; }
    public int? AccommodationTypeId { get; init; }
    public AccommodationPublicationStatus? Status { get; init; }
}

public sealed class ListOwnerAccommodationsQueryHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<ListOwnerAccommodationsQuery, PageResult<OwnerAccommodationDto>>
{
    public Task<PageResult<OwnerAccommodationDto>> Handle(ListOwnerAccommodationsQuery request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var query = db.Accommodations.AsNoTracking()
            .Where(accommodation => accommodation.OwnerId == ownerId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(x => x.Name.Contains(term) ||
                (x.RoomNumber != null && x.RoomNumber.Contains(term)));
        }
        if (request.CityId.HasValue)
            query = query.Where(x => x.Address.CityId == request.CityId);
        if (request.AccommodationTypeId.HasValue)
            query = query.Where(x => x.AccommodationTypeId == request.AccommodationTypeId);
        if (request.Status.HasValue)
            query = query.Where(x => x.PublicationStatus == request.Status);

        var list = query
            .OrderByDescending(accommodation => accommodation.CreatedAtUtc)
            .ThenByDescending(accommodation => accommodation.Id)
            .Select(OwnerAccommodationDto.Projection);

        return PageResult<OwnerAccommodationDto>.FromQueryableAsync(list, request.Paging, ct);
    }
}
