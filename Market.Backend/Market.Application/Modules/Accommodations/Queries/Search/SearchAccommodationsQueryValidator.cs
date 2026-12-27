using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Accommodations.Queries.Search
{
    public sealed class SearchAccommodationsQueryValidator : AbstractValidator<SearchAccommodationsQuery>
    {
        public SearchAccommodationsQueryValidator(TimeProvider timeProvider)
        {
            RuleFor(x => x.CheckInDate)
            .NotNull().WithMessage("Odaberi datum dolaska.")
            .Must(date => date is null || date >= DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime))
            .WithMessage("Datum dolaska ne može biti u prošlosti.");
            
            RuleFor(x => x.CheckOutDate)
            .NotNull().WithMessage("Odaberi datum odlaska.")
            .Must((query, date) => date is null || query.CheckInDate is null || date > query.CheckInDate)
            .WithMessage("Datum odlaska mora biti nakon datuma dolaska.");

            RuleFor(x => x.GuestCount)
            .NotNull().WithMessage("Unesi broj gostiju.")
            .GreaterThan(0).WithMessage("Broj gostiju mora biti veći od nule.");

            RuleFor(x => x.CityId)
            .NotNull().WithMessage("Odaberi grad.")
            .GreaterThan(0).WithMessage("Odaberi grad.");
        }
    }
}
