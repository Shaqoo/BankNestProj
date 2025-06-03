using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(x => x.Id);
            builder.HasIndex(a => a.UserName);

            builder.Property(a => a.Email).IsRequired().HasMaxLength(50);
            builder.Property(a => a.PasswordHash).IsRequired().HasMaxLength(300);
            builder.Property(a => a.HashSalt).IsRequired().HasMaxLength(150);

            builder.HasMany(a => a.UserRoles)
                   .WithOne(a => a.User)
                   .HasForeignKey(a => a.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(new User
            {
                Id = Guid.Parse("88e8d13a-4a6e-4a18-9cc3-87f62f564ada"),
                Email = "ShakirullahOhio@gmail.com",
                CreatedBy = "Shakirullah",
                HashSalt = "d08b4fb4-cdae-4841-89a7-a37d3fc19d51eb012524-180e-4127-9797-1bed34e94650",
                PasswordHash = "vd61YRFFSIHsbn15gK10i2oe7KTqb7rjYMWlxy6d0jFZF6vdjZ/4oMjHY/MQ+nPIT6U23fGaqeyXVa92W9QQupn5RSN2e6W8LTxzS1TNyeb7yfjrz0PXFOxnSs9NxV5c4Im/CFDi89WeGOOMxCxiKNdSKQoGDCVcIZacGhbqSYc=",
                UserName = "Shaqo_Admin",
                DateCreated = new DateTime(2024, 04, 22, 0, 0, 0, DateTimeKind.Utc),
                DateUpdated = new DateTime(2024, 04, 22, 0, 0, 0, DateTimeKind.Utc),
                LastLoggedIn = new DateTime(2024, 04, 22, 0, 0, 0, DateTimeKind.Utc),
                UpdatedBy = "",
                IsDeleted = false
            });
        }
    }


}
