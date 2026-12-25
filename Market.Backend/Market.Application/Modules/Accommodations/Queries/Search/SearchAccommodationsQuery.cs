using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Accommodations.Queries.Search
{
    public sealed class SearchAccommodationsQuery : BasePagedQuery<SearchAccommodationsQueryDto>
    {
        public int? CityId { get; init; }
        public DateOnly? CheckInDate { get; init; }
        public DateOnly? CheckOutDate { get; init; }
        public int? GuestCount { get; init; }
    }
}
