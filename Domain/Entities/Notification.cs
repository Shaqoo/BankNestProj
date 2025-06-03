using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Notification
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public required string Header { get; set; }
        public required string Message { get; set; }
        public DateTime DateCreated { get; set; }  = DateTime.UtcNow;
        public ICollection<NotificationRecipient> Recipients { get; set; } = [];
    }
}
