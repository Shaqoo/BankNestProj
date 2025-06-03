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
    public class NotificationEntityTypeConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n => n.Header)
                   .IsRequired()
                   .HasMaxLength(50);  

            builder.Property(n => n.Message)
                   .IsRequired();

            builder.HasMany(n => n.Recipients)
                   .WithOne(nr => nr.Notification)
                   .HasForeignKey(nr => nr.NotificationId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }


}
