using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Locations;

using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Static (reference) data that every environment needs, including production.
/// It is written into the migration with <c>HasData</c>, so it needs fixed Ids and fixed dates
/// (a value such as <c>DateTime.UtcNow</c> would change the model and create a new migration every time).
/// Demo data for development belongs in <see cref="DynamicDataSeeder"/>.
/// </summary>
public static class StaticDataSeeder
{
    private static readonly DateTime SeedDateUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedCurrencies(modelBuilder);
        SeedAccommodationTypes(modelBuilder);
        SeedAmenities(modelBuilder);
        SeedLocations(modelBuilder);
    }

    private static void SeedAmenities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AmenityCategoryEntity>().HasData(
            new AmenityCategoryEntity { Id = 1, Name = "Internet i zabava", CreatedAtUtc = SeedDateUtc },
            new AmenityCategoryEntity { Id = 2, Name = "Grijanje i hlađenje", CreatedAtUtc = SeedDateUtc },
            new AmenityCategoryEntity { Id = 3, Name = "Parking i pristup", CreatedAtUtc = SeedDateUtc },
            new AmenityCategoryEntity { Id = 4, Name = "Kuhinjski uređaji", CreatedAtUtc = SeedDateUtc },
            new AmenityCategoryEntity { Id = 5, Name = "Kupatilo i veš", CreatedAtUtc = SeedDateUtc },
            new AmenityCategoryEntity { Id = 6, Name = "Vanjski prostor i odmor", CreatedAtUtc = SeedDateUtc });

        modelBuilder.Entity<AmenityEntity>().HasData(
            new AmenityEntity { Id = 1, CategoryId = 1, Name = "WiFi", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 2, CategoryId = 1, Name = "Televizor", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 3, CategoryId = 2, Name = "Klima", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 4, CategoryId = 2, Name = "Grijanje", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 5, CategoryId = 3, Name = "Parking", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 6, CategoryId = 3, Name = "Lift", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 7, CategoryId = 4, Name = "Frižider", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 8, CategoryId = 4, Name = "Šporet", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 9, CategoryId = 4, Name = "Mikrovalna pećnica", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 10, CategoryId = 4, Name = "Mašina za suđe", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 11, CategoryId = 4, Name = "Aparat za kafu", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 12, CategoryId = 5, Name = "Veš mašina", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 13, CategoryId = 5, Name = "Sušilica za veš", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 14, CategoryId = 5, Name = "Fen za kosu", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 15, CategoryId = 6, Name = "Balkon", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 16, CategoryId = 6, Name = "Terasa", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 17, CategoryId = 6, Name = "Roštilj", CreatedAtUtc = SeedDateUtc },
            new AmenityEntity { Id = 18, CategoryId = 6, Name = "Bazen", CreatedAtUtc = SeedDateUtc });
    }

    private static void SeedAccommodationTypes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccommodationTypeEntity>().HasData(
            new AccommodationTypeEntity { Id = 1, Name = "Apartman", CreatedAtUtc = SeedDateUtc },
            new AccommodationTypeEntity { Id = 2, Name = "Vikendica", CreatedAtUtc = SeedDateUtc },
            new AccommodationTypeEntity { Id = AccommodationTypeEntity.HotelId, Name = "Hotel", CreatedAtUtc = SeedDateUtc });
    }

    /// <summary>
    /// Currencies and the fixed EUR rate. Rates of the other currencies change every day,
    /// so they are not reference data: in development they come from <see cref="DynamicDataSeeder"/>,
    /// otherwise the administrator enters them (or enables the exchange rate provider).
    /// </summary>
    private static void SeedCurrencies(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyEntity>().HasData(
            new CurrencyEntity { Id = 1, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 3, Code = "USD", Name = "Američki dolar", Symbol = "$", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 4, Code = "CHF", Name = "Švicarski franak", Symbol = "CHF", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 5, Code = "GBP", Name = "Britanska funta", Symbol = "£", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 6, Code = "RSD", Name = "Srpski dinar", Symbol = "RSD", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc });

        // The KM has been pegged to the euro since 1999 (currency board): 1 EUR = 1.95583 KM.
        modelBuilder.Entity<ExchangeRateEntity>().HasData(
            new ExchangeRateEntity
            {
                Id = 1,
                CurrencyId = 2,
                RateToBase = ExchangeRateEntity.EurRateToBam,
                ValidFromUtc = new DateTime(1999, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Source = "CBBiH (fiksni kurs)",
                CreatedAtUtc = SeedDateUtc
            });
    }
    private static void SeedLocations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CountryEntity>().HasData(
            new CountryEntity { Id = 1, Code = "BA", Name = "Bosna i Hercegovina", CreatedAtUtc = SeedDateUtc },
            new CountryEntity { Id = 2, Code = "HR", Name = "Hrvatska", CreatedAtUtc = SeedDateUtc },
            new CountryEntity { Id = 3, Code = "RS", Name = "Srbija", CreatedAtUtc = SeedDateUtc });
        modelBuilder.Entity<CityEntity>().HasData(
            new CityEntity { Id = 1, CountryId = 1, Name = "Sarajevo", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 2, CountryId = 1, Name = "Mostar", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 3, CountryId = 1, Name = "Banja Luka", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 4, CountryId = 2, Name = "Zagreb", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 5, CountryId = 2, Name = "Split", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 6, CountryId = 3, Name = "Beograd", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 7, CountryId = 3, Name = "Novi Sad", CreatedAtUtc = SeedDateUtc });
    }
}
