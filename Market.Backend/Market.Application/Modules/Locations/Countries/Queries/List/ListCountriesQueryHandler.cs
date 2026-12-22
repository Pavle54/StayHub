namespace Market.Application.Modules.Locations.Countries.Queries.List
{
    public sealed class ListCountriesQueryHandler(IAppDbContext context) : IRequestHandler<ListCountriesQuery, List<ListCountriesQueryDto>>
    {
        public async Task<List<ListCountriesQueryDto>> Handle(ListCountriesQuery request, CancellationToken cancellationToken)
        {
            var countries = await context.Countries
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new ListCountriesQueryDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name
                })
                .ToListAsync(cancellationToken);
            return countries;
        }
    }   
   
}
