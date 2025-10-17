using HW15_Project.Domain.Enums;
using HW15_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Data;

namespace HW15_Project.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Username)
                      .IsRequired()
                      .HasMaxLength(100);

            builder.Property(u => u.Password)
                      .IsRequired()
                      .HasMaxLength(200);

            builder.Property(u => u.Role)
                      .HasConversion<string>() 
                      .IsRequired();

            builder.Property(u => u.CreatedAt)
                      .HasDefaultValueSql("GETDATE()")
                      .ValueGeneratedOnAdd();

            builder.HasIndex(u => u.Username)
                      .IsUnique();

            builder.HasMany(u => u.Reservations)
                      .WithOne(r => r.User)
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.NoAction);

            builder.HasData
            (
            new User { Id = 1, Username = "Admin1", Password = "1234", Role = RoleEnum.Admin},
            new User { Id = 2, Username = "Receptionist1", Password = "1234", Role = RoleEnum.Receptionist},
            new User { Id = 3, Username = "User1", Password = "1234", Role = RoleEnum.NormalUser }
            );

        }
    }
}