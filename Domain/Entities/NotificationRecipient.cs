using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class NotificationRecipient
    {
            public Guid Id { get; set; } = Guid.NewGuid();
            public Guid NotificationId { get; set; }
            public Notification Notification { get; set; } = default!;
            public User User { get; set; } = default!;
            public Guid UserId { get; set; }
            public bool IsRead { get; set; } = false;
            public DateTime DateRead { get; set; }
    }
}
