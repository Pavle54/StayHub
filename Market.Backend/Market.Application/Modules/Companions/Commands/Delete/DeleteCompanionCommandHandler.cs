using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Commands.Delete
{
    public sealed class DeleteCompanionCommandHandler(
        IAppDbContext db,
        IAppCurrentUser currentUser)
        : IRequestHandler<DeleteCompanionCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteCompanionCommand request, CancellationToken ct)
        {
            var userId = currentUser.UserId
                ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
            var companion = await db.Companions
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.GuestId == userId, ct)
                ?? throw new MarketNotFoundException($"Saputnik nije pronađen.");
            db.Companions.Remove(companion);
            await db.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
