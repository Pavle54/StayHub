using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Reservations
{
    public enum ReservationStatus
    {
        Pending = 1,
        AwaitingPayment = 2,
        Confirmed = 3,
        Rejected = 4,
        Cancelled = 5,
        Expired = 6,
        Completed = 7
    }
}
