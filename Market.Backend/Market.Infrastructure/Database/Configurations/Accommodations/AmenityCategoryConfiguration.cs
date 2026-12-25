using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AmenityCategoryConfiguration : IEntityTypeConfiguration<AmenityCategoryEntity>
{
    public void Configure(EntityTypeBuilder<AmenityCategoryEntity> b)
    {
        b.ToTable("AmenityCategories");
        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(AmenityCategoryEntity.Constraints.NameMaxLength);
        b.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
