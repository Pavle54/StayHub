using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Seeders
{
    internal static class DemoAccommodationSeeder
    {
        public static async Task SeedAsync(DatabaseContext context)
        {
            if (await context.Accommodations.AnyAsync(a => a.Name == "Apartman Baščaršija"))
                return;

            var owner = await context.Users.SingleAsync(u => u.Email == AccommodationOwnerSeeder.FirstOwnerEmail);
            var guest = await context.Users.SingleAsync(u => u.Email == "nina.bijedic@email.com");
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var bascarsija = new AccommodationEntity
            {
                Name = "Apartman Baščaršija",
                OwnerId = owner.Id,
                AccommodationTypeId = 1,
                Capacity = 4,
                BaseNightlyPrice = 90m,
                PublicationStatus = AccommodationPublicationStatus.Published,
                Address = new AccommodationAddressEntity { CityId = 1 }
            };
            var vijecnica = new AccommodationEntity
            {
                Name = "Vijećnica",
                OwnerId = owner.Id,
                AccommodationTypeId = 1,
                Capacity = 2,
                BaseNightlyPrice = 120m,
                PublicationStatus = AccommodationPublicationStatus.Published,
                Address = new AccommodationAddressEntity { CityId = 1 }
            };
            var sarajevoTower = new AccommodationEntity
            {
                Name = "Sarajevo Tower",
                OwnerId = owner.Id,
                AccommodationTypeId = 1,
                Capacity = 6,
                BaseNightlyPrice = 150m,
                PublicationStatus = AccommodationPublicationStatus.Published,
                Address = new AccommodationAddressEntity { CityId = 1 }
            };
            var olimpik = new AccommodationEntity
            {
                Name = "Olimpik Hotel",
                OwnerId = owner.Id,
                AccommodationTypeId = 1,
                Capacity = 4,
                BaseNightlyPrice = 80m,
                PublicationStatus = AccommodationPublicationStatus.Published,
                Address = new AccommodationAddressEntity { CityId = 1 }
            };
            var mostar = new AccommodationEntity
            {
                Name = "Mostar Hotel",
                OwnerId = owner.Id,
                AccommodationTypeId = 1,
                Capacity = 4,
                BaseNightlyPrice = 80m,
                PublicationStatus = AccommodationPublicationStatus.Published,
                Address = new AccommodationAddressEntity { CityId = 2 }
            };

            context.Accommodations.AddRange(bascarsija, vijecnica, sarajevoTower, olimpik,mostar);

            // ovdje dodaj rezervaciju
            context.Reservations.Add(new ReservationEntity
            {
                Accommodation = bascarsija,
                GuestId = guest.Id,
                CheckInDate = today.AddDays(5),
                CheckOutDate = today.AddDays(10),                
                GuestCount = 2,
                Status = ReservationStatus.Confirmed,
            });
            await context.SaveChangesAsync();

        }
    }
    
}
