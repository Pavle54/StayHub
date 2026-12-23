using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Locations.Cities.Queries.List
{
    public sealed class ListCitiesQuery: BasePagedQuery<ListCitiesQueryDto>
    {
        public string? Search { get; init; }
        public int? CountryId { get; init; }
    }
}
