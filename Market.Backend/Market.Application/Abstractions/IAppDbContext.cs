using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Locations;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Reservations;
using Market.Domain.Entities.Companions;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<PromotionEntity> Promotions { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<AccommodationEntity> Accommodations { get; }
    DbSet<AccommodationTypeEntity> AccommodationTypes { get; }
    DbSet<AmenityCategoryEntity> AmenityCategories { get; }
    DbSet<AmenityEntity> Amenities { get; }
    DbSet<AccommodationAmenityEntity> AccommodationAmenities { get; }
    DbSet<AccommodationHouseRuleEntity> AccommodationHouseRules { get; }

    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<CountryEntity> Countries { get; }
    DbSet<CityEntity> Cities { get; }

    DbSet<ReservationEntity> Reservations { get; }

    DbSet<CompanionEntity> Companions { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
