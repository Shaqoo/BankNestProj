using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public class ComplaintChatDto
    {
        public required Guid Id { get; set; }
        [Required]
        public Guid ComplaintId { get; set; }

        [Required]
        public string SenderUserId { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        public bool IsDelivered { get; set; }

        public bool IsRead { get; set; }

        public DateTime? ReadAt { get; set; }
    }
    public class CreateComplaintChatDto
    {
        [Required]
        public Guid ComplaintId { get; set; }

        [Required]
        public string SenderUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;
    }

}
