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
    public class ComplaintEntityTypeConfiguration : IEntityTypeConfiguration<Complaint>
    {
        public void Configure(EntityTypeBuilder<Complaint> builder)
        {
            builder.ToTable("Complaints");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                   .ValueGeneratedOnAdd();

            
            builder.Property(c => c.CreatedBy)
                   .IsRequired()
                   .HasMaxLength(50);  

             
            builder.Property(c => c.ComplaintTitle)
                   .IsRequired()
                   .HasMaxLength(50);  

            builder.Property(c => c.ComplaintDescription)
                   .IsRequired()
                   .HasMaxLength(1000); 

             
            builder.Property(c => c.Response)
                   .HasMaxLength(1000); 

            builder.HasOne(c => c.Account)
                   .WithMany(a => a.Complaints) 
                   .HasForeignKey(c => c.AccountId)
                   .OnDelete(DeleteBehavior.Cascade);  

            builder.HasMany(c => c.Messages)
                   .WithOne(m => m.Complaint)
                   .HasForeignKey(m => m.ComplaintId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
