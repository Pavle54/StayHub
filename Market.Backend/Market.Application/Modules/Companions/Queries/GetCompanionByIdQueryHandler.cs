using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Queries
{
    public sealed class GetCompanionByIdQueryHandler(IAppDbContext context, IAppCurrentUser currentUser) : IRequestHandler<GetCompanionByIdQuery, GetCompanionByIdQueryDto>
    {
        public async Task<GetCompanionByIdQueryDto> Handle(GetCompanionByIdQuery request, CancellationToken ct)
        {
            if (currentUser.UserId is null)
            {
                throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
            }
            var companion = await context.Companions
                .Where(c => c.Id == request.Id && c.GuestId == currentUser.UserId)
                .Select(c => new GetCompanionByIdQueryDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Relationship = c.Relationship,
                    DateOfBirth = c.DateOfBirth
                })
                .FirstOrDefaultAsync(ct);
            if (companion is null)
            {
                throw new MarketNotFoundException($"Saputnik nije pronađen.");
            }
            return companion;
        }    
    }
}
