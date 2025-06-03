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
    public class UserRoleEntityTypeConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.HasKey(x => new { x.UserId, x.RoleId });

            builder.HasData(new UserRole
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                RoleId = Guid.Parse("dd9d3ae5-c9b4-472b-bc0d-d17a0f92be5c"),
                UserId = Guid.Parse("88e8d13a-4a6e-4a18-9cc3-87f62f564ada")
            });
        }
    }
}
