using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Queries
{

    public sealed class ListCompanionsQueryHandler(IAppDbContext context, IAppCurrentUser currentUser) : IRequestHandler<ListCompanionsQuery, PageResult<ListCompanionsQueryDto>>
    {
        public async Task<PageResult<ListCompanionsQueryDto>> Handle(ListCompanionsQuery request, CancellationToken cancellationToken)
        {
            if (currentUser.UserId is null)
            {
                throw new MarketUnauthorizedException("Korisnik nije prijavljen.");
            }
            var query = context.Companions.AsNoTracking().Where(c => c.GuestId == currentUser.UserId);
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(c => c.FirstName.Contains(search) || c.LastName.Contains(search));
            }
            var projected = query
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ThenBy(c => c.Id)
                .Select(c => new ListCompanionsQueryDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    DateOfBirth = c.DateOfBirth,
                    Relationship = c.Relationship
                });
            return await PageResult<ListCompanionsQueryDto>.FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}
