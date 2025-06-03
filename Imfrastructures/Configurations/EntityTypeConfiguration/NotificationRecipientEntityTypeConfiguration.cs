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
    public class NotificationRecipientEntityTypeConfiguration : IEntityTypeConfiguration<NotificationRecipient>
    {
        public void Configure(EntityTypeBuilder<NotificationRecipient> builder)
        {
            builder.HasKey(nr => new { nr.NotificationId, nr.UserId });

            builder.HasOne(nr => nr.Notification)
                   .WithMany(n => n.Recipients)
                   .HasForeignKey(nr => nr.NotificationId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(nr => nr.IsRead)
                   .HasDefaultValue(false);

        }
    }


}
