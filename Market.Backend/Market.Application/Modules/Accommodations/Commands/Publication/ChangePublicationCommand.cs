using Market.Domain.Entities.Reservations;
using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands.Publication;

public enum PublicationAction { Publish, Withdraw, Remove }

public sealed record ChangePublicationCommand(int Id, PublicationAction Action) : IRequest<AccommodationPublicationStatus?>;

public sealed class ChangePublicationCommandHandler(IAppDbContext db, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<ChangePublicationCommand, AccommodationPublicationStatus?>
{
    public async Task<AccommodationPublicationStatus?> Handle(ChangePublicationCommand request, CancellationToken ct)
    {
        var ownerId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
        var listing = await db.Accommodations
            .Include(x => x.Address)
            .SingleOrDefaultAsync(x => x.Id == request.Id && x.OwnerId == ownerId, ct)
            ?? throw new MarketNotFoundException("Smještaj nije pronađen.");

        var status = listing.PublicationStatus;
        switch (request.Action)
        {
            case PublicationAction.Publish when AccommodationPublication.CanPublish(status):
                if (!AccommodationPublication.HasRequiredDetails(listing))
                    throw new MarketBusinessRuleException("accommodation.incomplete",
                        "Prije objave odaberi Uredi i dopuni podatke o smještaju, opis, grad, ulicu i kućni broj ili bb.");
                listing.PublicationStatus = AccommodationPublicationStatus.Published;
                break;

            case PublicationAction.Withdraw when status == AccommodationPublicationStatus.Published:
                listing.PublicationStatus = AccommodationPublicationStatus.Withdrawn;
                break;

            case PublicationAction.Remove when status is AccommodationPublicationStatus.Draft or AccommodationPublicationStatus.Withdrawn:
                var reservations = db.Reservations.Where(r => r.AccommodationId == listing.Id);
                var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
                if (await reservations.AnyAsync(r => r.Status == ReservationStatus.Confirmed && r.CheckOutDate > today, ct))
                    throw new MarketBusinessRuleException("accommodation.confirmedStay",
                        "Oglas se može arhivirati tek nakon odlaska posljednjeg gosta s potvrđenom rezervacijom. Do tada možeš uređivati upute za dolazak.");

                if (status == AccommodationPublicationStatus.Draft &&
                    AccommodationPublication.CanDeleteDraft(status, await reservations.IgnoreQueryFilters().AnyAsync(ct)))
                    db.Accommodations.Remove(listing);
                else
                    listing.PublicationStatus = AccommodationPublicationStatus.Archived;
                break;

            default:
                throw new MarketBusinessRuleException("accommodation.invalidStatus",
                    "Ova radnja nije moguća u trenutnom statusu oglasa. Osvježi listu i pokušaj ponovo.");
        }

        await db.SaveChangesAsync(ct);
        return listing.IsDeleted ? null : listing.PublicationStatus;
    }
}
