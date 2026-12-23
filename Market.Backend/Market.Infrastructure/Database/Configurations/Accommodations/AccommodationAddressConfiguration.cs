using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Locations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationAddressConfiguration : IEntityTypeConfiguration<AccommodationAddressEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationAddressEntity> b)
    {
        b.ToTable("AccommodationAddresses");
        b.HasIndex(x => x.CityId);
        b.HasOne<CityEntity>()
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
