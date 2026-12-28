using Market.Application.Abstractions;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Locations;
using Market.Domain.Entities.Reservations;
using Market.Domain.Entities.Companions;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<ProductCategoryEntity> ProductCategories => Set<ProductCategoryEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<PromotionEntity> Promotions => Set<PromotionEntity>();
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<AccommodationEntity> Accommodations => Set<AccommodationEntity>();
    public DbSet<AccommodationTypeEntity> AccommodationTypes => Set<AccommodationTypeEntity>();
    public DbSet<AmenityCategoryEntity> AmenityCategories => Set<AmenityCategoryEntity>();
    public DbSet<AmenityEntity> Amenities => Set<AmenityEntity>();
    public DbSet<AccommodationAmenityEntity> AccommodationAmenities => Set<AccommodationAmenityEntity>();
    public DbSet<AccommodationHouseRuleEntity> AccommodationHouseRules => Set<AccommodationHouseRuleEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();

    public DbSet<CountryEntity> Countries => Set<CountryEntity>();
    public DbSet<CityEntity> Cities => Set<CityEntity>();

    public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();
    
    public DbSet<CompanionEntity> Companions => Set<CompanionEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}
