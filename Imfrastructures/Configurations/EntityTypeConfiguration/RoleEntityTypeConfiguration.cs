using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class RoleEntityTypeConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(p => p.Id);
            builder.HasIndex(x => x.Name);
            builder.Property(x => x.Description).HasMaxLength(100).IsRequired();

            builder.HasMany(a => a.UserRoles)
                   .WithOne(a => a.Role)
                   .HasForeignKey(a => a.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Role
                {
                    Id = Guid.Parse("dd9d3ae5-c9b4-472b-bc0d-d17a0f92be5c"),
                    CreatedBy = "Shakirullah",
                    Description = "The Overall Head Of This Banking System",
                    Name = "Admin",
                    DateCreated = new DateTime(2024, 04, 22, 0, 0, 0, DateTimeKind.Utc)
                },
                new Role
                {
                    Id = Guid.Parse("a1234567-bcde-4abc-b123-9876543210aa"),
                    CreatedBy = "Shakirullah",
                    Description = "The Absolute User",
                    Name = "App_Customer",
                    DateCreated = new DateTime(2024, 04, 22, 0, 0, 0, DateTimeKind.Utc)
                },
                new Role
                {
                    Id = Guid.Parse("b1234567-bcde-4abc-b123-9876543210bb"),
                    CreatedBy = "Shakirullah",
                    Description = "The Manager Of The Accounts",
                    Name = "App_BankOfficer",
                    DateCreated = new DateTime(2024, 04, 22, 0, 0, 0, DateTimeKind.Utc)
                }
      );
        }
    }


}
