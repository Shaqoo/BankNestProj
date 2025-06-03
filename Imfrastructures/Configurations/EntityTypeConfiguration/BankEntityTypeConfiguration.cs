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
    public class BankEntityTypeConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> builder)
        {
             builder.ToTable(nameof(Bank));
             builder.HasKey(x => x.Id);
             builder.HasIndex(x => x.Name);
             builder.HasMany(a => a.Accounts).WithOne(a => a.Bank).HasForeignKey(a => a.BankId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
