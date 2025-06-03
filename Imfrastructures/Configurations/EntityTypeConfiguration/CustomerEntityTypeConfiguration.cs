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
    public class CustomerEntityTypeConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(a => a.Id);

            builder.HasIndex(a => a.Email).IsUnique();

            builder.Property(a => a.FullName).
                IsRequired().HasMaxLength(50);

            builder.Property(a => a.Phone).
                IsRequired().HasMaxLength(20);

            builder.HasOne(x => x.Account);
        }
    }
}
