using Market.Domain.Entities.Locations;

namespace Market.Infrastructure.Database.Configurations.Locations
{
    public sealed class CityConfiguration : IEntityTypeConfiguration<CityEntity>
    {
        public void Configure(EntityTypeBuilder<CityEntity> builder)
        {
            builder
                .ToTable("Cities");
            builder
                .Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(CityEntity.Constraints.NameMaxLength);
            // Unique only among non-deleted cities (soft delete keeps the row).
            builder
                .HasIndex(x => new { x.Name, x.CountryId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
            builder
                .HasOne(x => x.Country)
                .WithMany(x => x.Cities)
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
