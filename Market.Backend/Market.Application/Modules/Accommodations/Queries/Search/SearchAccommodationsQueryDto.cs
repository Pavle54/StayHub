using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Accommodations.Queries.Search
{
    public sealed class SearchAccommodationsQueryDto
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string AccommodationTypeName { get; set; }
        public required int Capacity { get; set; }
        public required decimal BaseNightlyPrice { get; set; }
    }
}
