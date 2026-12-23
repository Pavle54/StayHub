using Market.Domain.Entities.Locations;
namespace Market.Infrastructure.Database.Configurations.Locations
{
    public sealed class CountryConfiguration : IEntityTypeConfiguration<CountryEntity>
    {
        public void Configure(EntityTypeBuilder<CountryEntity> builder)
        {
            builder
                .ToTable("Countries");
            builder
                .Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(CountryEntity.Constraints.CodeLength)
                .IsFixedLength();
            builder
                .Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(CountryEntity.Constraints.NameMaxLength);
            // Unique only among non-deleted countries (soft delete keeps the row).
            builder
                .HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        }
    }
}
