using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class ComplaintMessageEntityTypeConfiguration : IEntityTypeConfiguration<ComplaintChatMessage>
    {
        public void Configure(EntityTypeBuilder<ComplaintChatMessage> builder)
        {
            builder.HasKey(m => m.Id);

            builder.HasOne(m => m.Complaint)
                  .WithMany(c => c.Messages)
                  .HasForeignKey(m => m.ComplaintId)
                  .OnDelete(DeleteBehavior.Cascade);  

            builder.Property(m => m.Message)
                  .IsRequired()
                  .HasMaxLength(1000);

            builder.Property(m => m.SenderUserId)
                  .IsRequired();
 
        }
    }
}
