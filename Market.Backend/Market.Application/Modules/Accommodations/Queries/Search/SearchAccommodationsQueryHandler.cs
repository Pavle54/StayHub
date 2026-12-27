using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Accommodations.Queries.Search
{
    public sealed class SearchAccommodationsQueryHandler(IAppDbContext context) : IRequestHandler<SearchAccommodationsQuery, PageResult<SearchAccommodationsQueryDto>>
    {
        public async Task<PageResult<SearchAccommodationsQueryDto>> Handle(SearchAccommodationsQuery request, CancellationToken cancellationToken)
        {
            var query = context.Accommodations.AsNoTracking()
                .Where(x =>x.PublicationStatus == AccommodationPublicationStatus.Published)
                .Where(x => x.Address.CityId == request.CityId)
                .Where(x => x.Capacity >= request.GuestCount)
                .Where(a => !context.Reservations.Any(r =>
                       r.AccommodationId == a.Id
                       && (r.Status == ReservationStatus.AwaitingPayment || r.Status == ReservationStatus.Confirmed)
                       && r.CheckInDate < request.CheckOutDate
                       && r.CheckOutDate > request.CheckInDate));

            var projected = query
                .OrderBy(a => a.Name)
                .ThenBy(a => a.Id)
                .Select(a => new SearchAccommodationsQueryDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    AccommodationTypeName = a.AccommodationType.Name,
                    Capacity = a.Capacity,
                    BaseNightlyPrice = a.BaseNightlyPrice
                });
            return await PageResult<SearchAccommodationsQueryDto>.FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}
