

using HW15_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW15_Project.Infrastructure.Configurations
{
    public class HotelRoomConfiguration : IEntityTypeConfiguration<HotelRoom>
    {
        public void Configure(EntityTypeBuilder<HotelRoom> builder)
        {
            builder.ToTable("HotelRooms");

            builder.HasKey(hr => hr.Id);

            builder.Property(hr => hr.RoomNumber)
                  .IsRequired()
                  .HasMaxLength(50);

            builder.Property(hr => hr.Capacity)
                  .IsRequired();

            builder.Property(hr => hr.PricePerNight)
                  .IsRequired();

            builder.Property(hr => hr.CreatedAt)
                  .HasDefaultValueSql("GETDATE()")
                  .ValueGeneratedOnAdd();

            builder.HasIndex(hr => hr.RoomNumber)
                  .IsUnique();

            builder.HasMany(hr => hr.Reservations)
                  .WithOne(rv => rv.HotelRoom)
                  .HasForeignKey(rv => rv.RoomId)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(hr => hr.RoomDetail)
                  .WithOne(rd => rd.HotelRoom)
                  .HasForeignKey<RoomDetail>(rd => rd.RoomId)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasData
                (
                new HotelRoom { Id = 1, RoomNumber = "101", Capacity = 1, PricePerNight = 100},
                new HotelRoom { Id = 2, RoomNumber = "102", Capacity = 3, PricePerNight = 150}
                );
        }
    }
}
