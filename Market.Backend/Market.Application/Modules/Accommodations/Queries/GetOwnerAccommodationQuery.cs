namespace Market.Application.Modules.Accommodations.Queries;

public sealed record GetOwnerAccommodationQuery(int Id) : IRequest<OwnerAccommodationDto>;

public sealed class GetOwnerAccommodationQueryHandler(IAppDbContext db, IAppCurrentUser currentUser)
    : IRequestHandler<GetOwnerAccommodationQuery, OwnerAccommodationDto>
{
    public async Task<OwnerAccommodationDto> Handle(GetOwnerAccommodationQuery request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        return await db.Accommodations.AsNoTracking()
            .Where(accommodation => accommodation.Id == request.Id && accommodation.OwnerId == ownerId)
            .Select(OwnerAccommodationDto.Projection)
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Smještaj nije pronađen.");
    }
}
