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
    public class LoanRepaymentEntityTypeConfiguration : IEntityTypeConfiguration<LoanRepayment>
    {
        public void Configure(EntityTypeBuilder<LoanRepayment> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RepaymentAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.RemainingBalance)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(r => r.RepaymentDate)
                .IsRequired();

            builder.HasOne(r => r.Loan)
                .WithMany(l => l.LoanRepayments)
                .HasForeignKey(r => r.LoanId)
                .OnDelete(DeleteBehavior.Cascade);   
        }
    }

}
