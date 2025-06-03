using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ComplaintChatMessage
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid ComplaintId { get; set; }
        public Complaint Complaint { get; set; } = default!;

        public required string SenderUserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsDelivered { get; set; } = false;
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }
    }
}
