

using HW15_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW15_Project.Infrastructure.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(rv => rv.Id);

            builder.Property(rv => rv.CheckInDate)
                  .IsRequired();

            builder.Property(rv => rv.CheckOutDate)
                  .IsRequired();

            builder.Property(rv => rv.Status)
                  .HasConversion<string>()
                  .IsRequired();

            builder.Property(rv => rv.CreatedAt)
                  .HasDefaultValueSql("GETDATE()")
                  .ValueGeneratedOnAdd();

            builder.HasOne(r => r.User)
                    .WithMany(u => u.Reservations)
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.NoAction); 

            builder.HasOne(r => r.HotelRoom)
                   .WithMany(hr => hr.Reservations)
                   .HasForeignKey(r => r.RoomId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
