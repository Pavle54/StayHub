using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AmenityConfiguration : IEntityTypeConfiguration<AmenityEntity>
{
    public void Configure(EntityTypeBuilder<AmenityEntity> b)
    {
        b.ToTable("Amenities");
        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(AmenityEntity.Constraints.NameMaxLength);
        b.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        b.HasOne(x => x.Category).WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
