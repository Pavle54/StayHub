using Market.Domain.Entities.Accommodations;

namespace Market.Infrastructure.Database.Configurations.Accommodations;

public sealed class AccommodationHouseRuleConfiguration : IEntityTypeConfiguration<AccommodationHouseRuleEntity>
{
    public void Configure(EntityTypeBuilder<AccommodationHouseRuleEntity> b)
    {
        b.ToTable("AccommodationHouseRules");
        b.Property(x => x.RuleKind).HasConversion<string>().HasMaxLength(32);
        b.Property(x => x.Decision).HasConversion<string>().HasMaxLength(24);
        b.Property(x => x.GuestNote).HasMaxLength(AccommodationHouseRuleEntity.NoteMaxLength);
        b.HasOne<AccommodationEntity>().WithMany(x => x.HouseRules)
            .HasForeignKey(x => x.AccommodationId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.AccommodationId, x.RuleKind })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
