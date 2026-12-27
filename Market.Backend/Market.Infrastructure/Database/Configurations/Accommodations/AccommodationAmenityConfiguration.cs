using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationAmenityConfiguration : IEntityTypeConfiguration<AccommodationAmenityEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationAmenityEntity> b)
    {
        b.ToTable("AccommodationAmenities", t => t.HasCheckConstraint(
            "CK_AccommodationAmenities_Quantity", "[Quantity] IS NULL OR [Quantity] > 0"));
        b.HasOne(x => x.Amenity).WithMany()
            .HasForeignKey(x => x.AmenityId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.GuestNote).HasMaxLength(AccommodationAmenityEntity.NoteMaxLength);
        b.HasOne<AccommodationEntity>().WithMany(x => x.Amenities)
            .HasForeignKey(x => x.AccommodationId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.AccommodationId, x.AmenityId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
