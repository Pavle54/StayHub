using Market.Domain.Entities.Companions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Commands.Create
{
    public sealed class CreateCompanionCommandHandler(
        IAppDbContext db,
        IAppCurrentUser currentUser)
        : IRequestHandler<CreateCompanionCommand, int>
    {
        public async Task<int> Handle(CreateCompanionCommand request, CancellationToken ct)
        {
            var userId = currentUser.UserId
                ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
            var companion = new CompanionEntity
            {
                GuestId = userId,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Relationship = request.Relationship.Trim(),
                DateOfBirth = request.DateOfBirth!.Value
            };
            db.Companions.Add(companion);
            await db.SaveChangesAsync(ct);
            return companion.Id;
        }
    
    }
}
