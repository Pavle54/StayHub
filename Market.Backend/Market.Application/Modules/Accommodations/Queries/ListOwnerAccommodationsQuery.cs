namespace Market.Application.Modules.Accommodations.Queries;

public sealed class ListOwnerAccommodationsQuery : BasePagedQuery<OwnerAccommodationDto>
{
}

public sealed class ListOwnerAccommodationsQueryHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<ListOwnerAccommodationsQuery, PageResult<OwnerAccommodationDto>>
{
    public Task<PageResult<OwnerAccommodationDto>> Handle(ListOwnerAccommodationsQuery request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var list = db.Accommodations.AsNoTracking()
            .Where(accommodation => accommodation.OwnerId == ownerId)
            .OrderByDescending(accommodation => accommodation.CreatedAtUtc)
            .ThenByDescending(accommodation => accommodation.Id)
            .Select(OwnerAccommodationDto.Projection);

        return PageResult<OwnerAccommodationDto>.FromQueryableAsync(list, request.Paging, ct);
    }
}
