using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationAddressConfiguration : IEntityTypeConfiguration<AccommodationAddressEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationAddressEntity> b)
    {
        b.ToTable("AccommodationAddresses");
        b.HasIndex(x => x.CityId);
    }
}
