using System;
using System.Collections.Generic;
using System.Text;
using Market.Domain.Entities.Companions;
namespace Market.Application.Modules.Companions.Commands.Update
{
    public sealed class UpdateCompanionCommandHandler(
        IAppDbContext db,
        IAppCurrentUser currentUser)
        : IRequestHandler<UpdateCompanionCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateCompanionCommand request, CancellationToken ct)
        {
            var userId = currentUser.UserId
                ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
            var companion = await db.Companions
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.GuestId == userId, ct)
                ?? throw new MarketNotFoundException($"Saputnik nije pronađen.");
            companion.FirstName = request.FirstName.Trim();
            companion.LastName = request.LastName.Trim();
            companion.Relationship = request.Relationship.Trim();
            companion.DateOfBirth = request.DateOfBirth!.Value;
            await db.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
