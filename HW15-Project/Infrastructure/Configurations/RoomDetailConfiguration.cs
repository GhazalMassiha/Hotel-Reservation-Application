

using HW15_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW15_Project.Infrastructure.Configurations
{
    public class RoomDetailConfiguration : IEntityTypeConfiguration<RoomDetail>
    {
        public void Configure(EntityTypeBuilder<RoomDetail> builder)
        {
            builder.ToTable("RoomDetails");

            builder.HasKey(rd => rd.RoomId);

            builder.Property(rd => rd.Description)
                  .HasMaxLength(500);

            builder.Property(rd => rd.HasWifi)
                  .IsRequired();

            builder.Property(rd => rd.HasAirConditioner)
                  .IsRequired();

            builder.HasData
                (
                  new RoomDetail { RoomId = 1, Description = "Master Bedroom With Great View", HasWifi = true, HasAirConditioner = true },
                  new RoomDetail { RoomId = 2, Description = "Small But Cozy", HasWifi = false, HasAirConditioner = false }
                );
        }
    }
}
