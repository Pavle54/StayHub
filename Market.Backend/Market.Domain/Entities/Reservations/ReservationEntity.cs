using Market.Domain.Common;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Reservations
{
    public class ReservationEntity:BaseEntity
    {
        public int GuestId { get; set; }
        public MarketUserEntity? Guest { get; set; }
        public int AccommodationId { get; set; }
        public AccommodationEntity? Accommodation { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int GuestCount { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
