using Market.Domain.Entities.Accommodations;
using Market.Domain.Entities.Locations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationAddressConfiguration : IEntityTypeConfiguration<AccommodationAddressEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationAddressEntity> b)
    {
        b.ToTable("AccommodationAddresses");
        b.Property(x => x.Street).HasMaxLength(AccommodationAddressEntity.Constraints.StreetMaxLength);
        b.Property(x => x.StreetNumber).HasMaxLength(AccommodationAddressEntity.Constraints.StreetNumberMaxLength);
        b.Property(x => x.PostalCode).HasMaxLength(AccommodationAddressEntity.Constraints.PostalCodeMaxLength);
        b.Property(x => x.ArrivalInstructions).HasMaxLength(AccommodationAddressEntity.Constraints.InstructionsMaxLength);
        b.HasIndex(x => x.CityId);
        b.HasOne<CityEntity>()
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
