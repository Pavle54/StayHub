using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands.CreateDraft;

public sealed class CreateAccommodationDraftCommandHandler(
    IAppDbContext db,
    IAppCurrentUser currentUser)
    : IRequestHandler<CreateAccommodationDraftCommand, int>
{
    public async Task<int> Handle(CreateAccommodationDraftCommand request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var accommodation = new AccommodationEntity
        {
            OwnerId = ownerId,
            Address = new AccommodationAddressEntity()
        };
        await request.ApplyAsync(accommodation, db, ct);

        db.Accommodations.Add(accommodation);
        await db.SaveChangesAsync(ct);

        return accommodation.Id;
    }
}
