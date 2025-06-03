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
    public class TransactionEntityTypeConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
                builder.ToTable("Transactions");

                builder.HasKey(t => t.Id);

                builder.Property(t => t.Id)
                       .ValueGeneratedOnAdd();
           
                builder.Property(t => t.IsDeleted)
                       .HasDefaultValue(false);
             
                builder.HasOne(t => t.Account)
                       .WithMany(a => a.Transactions)
                       .HasForeignKey(t => t.AccountId)
                       .OnDelete(DeleteBehavior.Cascade);

                 
                builder.Property(t => t.AccountId)
                       .IsRequired();

                 
                builder.Property(t => t.Narration)
                       .HasMaxLength(100);

                 
                builder.Property(t => t.ReferenceNumber)
                       .IsRequired();

                 
                builder.Property(t => t.RecipientAccount)
                       .IsRequired()
                       .HasMaxLength(100);

                 
                builder.Property(t => t.Amount)
                       .HasColumnType("decimal(18,2)")
                       .IsRequired();

                 
                builder.Property(t => t.TransactionType)
                       .HasConversion<string>()
                       .IsRequired();

                 
                builder.Property(t => t.Status)
                       .HasConversion<string>()
                       .IsRequired();

        }

    }
}

