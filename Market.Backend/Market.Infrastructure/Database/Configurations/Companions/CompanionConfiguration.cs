using Market.Domain.Entities.Companions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Companions
{
    public sealed class CompanionConfiguration : IEntityTypeConfiguration<CompanionEntity>
    {
        public void Configure(EntityTypeBuilder<CompanionEntity> builder)
        {
            builder
                .ToTable("Companions");
            builder
                .Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(CompanionEntity.Constraints.FirstNameMaxLength);
            builder
                .Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(CompanionEntity.Constraints.LastNameMaxLength);
            builder
                .Property(x => x.DateOfBirth)
                .IsRequired();
            builder
                .Property(x => x.Relationship)
                .IsRequired()
                .HasMaxLength(CompanionEntity.Constraints.RelationshipMaxLength);
            builder
                .HasOne(x => x.Guest)
                .WithMany()
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }    
}
