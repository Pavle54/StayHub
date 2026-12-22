using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationConfiguration : IEntityTypeConfiguration<AccommodationEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationEntity> b)
    {
        b.ToTable("Accommodations");
        b.Property(x => x.Name).HasMaxLength(AccommodationEntity.NameMaxLength);

        b.HasOne(x => x.Owner).WithMany()
            .HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.AccommodationType).WithMany()
            .HasForeignKey(x => x.AccommodationTypeId).OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Address).WithOne()
            .HasForeignKey<AccommodationAddressEntity>(x => x.AccommodationId);
    }
}
