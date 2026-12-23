using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationTypeConfiguration : IEntityTypeConfiguration<AccommodationTypeEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationTypeEntity> b)
    {
        b.ToTable("AccommodationTypes");
        b.Property(x => x.Name).HasMaxLength(AccommodationTypeEntity.Constraints.NameMaxLength);
        b.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
