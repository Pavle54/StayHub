using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationConfiguration : IEntityTypeConfiguration<AccommodationEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationEntity> b)
    {
        b.ToTable("Accommodations", table => table.HasCheckConstraint(
            "CK_Accommodations_HotelRoom",
            $"([AccommodationTypeId] = {AccommodationTypeEntity.HotelId} AND [RoomNumber] IS NOT NULL AND LEN(TRIM([RoomNumber])) > 0) " +
            $"OR ([AccommodationTypeId] <> {AccommodationTypeEntity.HotelId} AND [RoomNumber] IS NULL)"));
        b.Property(x => x.Name).HasMaxLength(AccommodationEntity.NameMaxLength);
        b.Property(x => x.RoomNumber).HasMaxLength(AccommodationEntity.RoomNumberMaxLength);
        b.HasIndex(x => x.OwnerId);
        b.HasIndex(x => new { x.OwnerId, x.Name, x.RoomNumber })
            .IsUnique()
            .HasFilter("[RoomNumber] IS NOT NULL AND [IsDeleted] = 0");

        b.HasOne(x => x.Owner).WithMany()
            .HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.AccommodationType).WithMany()
            .HasForeignKey(x => x.AccommodationTypeId).OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Address).WithOne()
            .HasForeignKey<AccommodationAddressEntity>(x => x.AccommodationId);
    }
}
