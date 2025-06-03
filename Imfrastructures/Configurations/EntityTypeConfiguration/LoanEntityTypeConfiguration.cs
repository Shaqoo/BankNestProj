using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class LoanEntityTypeConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(l => l.Id);

            builder.HasIndex(l => l.AccountId);
            builder.Property(l => l.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(l => l.TotalAmountWithInterest)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(l => l.InterestRate)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            builder.Property(l => l.TermInMonths)
                .IsRequired();

            builder.Property(l => l.StartDate)
                .IsRequired();

            builder.Property(t => t.Status)
                      .HasConversion<int>()
                      .IsRequired();

            builder.HasMany(l => l.LoanRepayments)
                .WithOne(r => r.Loan)
                .HasForeignKey(r => r.LoanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Account)
                  .WithMany(o => o.Loans)
                  .HasForeignKey(a => a.AccountId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
