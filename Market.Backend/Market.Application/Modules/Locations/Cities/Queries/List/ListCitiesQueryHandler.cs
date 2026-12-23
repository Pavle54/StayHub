using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Locations.Cities.Queries.List
{
    public sealed class ListCitiesQueryHandler(IAppDbContext context) : IRequestHandler<ListCitiesQuery, PageResult<ListCitiesQueryDto>>
    {        
        public async Task<PageResult<ListCitiesQueryDto>> Handle(ListCitiesQuery request, CancellationToken cancellationToken)
        {
            var query = context.Cities.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(c => c.Name.Contains(search));
            }
            if(request.CountryId!=null)
            {
                query = query.Where(c => c.CountryId == request.CountryId);
            }            

            var projected = query
                .OrderBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Select(c => new ListCitiesQueryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    CountryId = c.CountryId,
                    CountryName = c.Country!.Name
                });

            return await PageResult<ListCitiesQueryDto>.FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}
