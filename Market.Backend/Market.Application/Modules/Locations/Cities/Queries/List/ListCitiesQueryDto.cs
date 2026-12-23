using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Locations.Cities.Queries.List
{
    public sealed class ListCitiesQueryDto
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required int CountryId { get; set; }
        public required string CountryName { get; set; }
    }
}
