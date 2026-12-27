using Market.Domain.Entities.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Reservations
{
    public sealed class ReservationConfiguration: IEntityTypeConfiguration<ReservationEntity>
    {
        public void Configure(EntityTypeBuilder<ReservationEntity> builder)
        {
            builder
                .ToTable("Reservations");
            builder
                .Property(x => x.CheckInDate)
                .IsRequired();
            builder
                .Property(x => x.CheckOutDate)
                .IsRequired();
            builder
                .Property(x => x.GuestCount)
                .IsRequired();
            builder
                .Property(x => x.Status)
                .IsRequired();
            builder
                .HasOne(x => x.Guest)
                .WithMany()
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasOne(x => x.Accommodation)
                .WithMany()
                .HasForeignKey(x => x.AccommodationId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasIndex(x => new { x.AccommodationId, x.CheckInDate, x.CheckOutDate });
                
        }
    }
}
