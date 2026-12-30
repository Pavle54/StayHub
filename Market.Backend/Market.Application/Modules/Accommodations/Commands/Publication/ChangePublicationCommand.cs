using Market.Domain.Entities.Accommodations;

namespace Market.Application.Modules.Accommodations.Commands.Publication;

public enum PublicationAction { Publish, Withdraw, Remove }

public sealed record ChangePublicationCommand(int Id, PublicationAction Action) : IRequest<AccommodationPublicationStatus?>;

public sealed class ChangePublicationCommandHandler(IAppDbContext db, IAppCurrentUser currentUser)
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

            case PublicationAction.Remove when status == AccommodationPublicationStatus.Draft:
                // Even a cancelled or soft-deleted booking is part of the listing's history.
                var hasHistory = await db.Reservations.IgnoreQueryFilters().AnyAsync(r => r.AccommodationId == listing.Id, ct);
                if (AccommodationPublication.CanDeleteDraft(status, hasHistory))
                    db.Accommodations.Remove(listing);
                else
                    listing.PublicationStatus = AccommodationPublicationStatus.Archived;
                break;

            case PublicationAction.Remove when status == AccommodationPublicationStatus.Withdrawn:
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
