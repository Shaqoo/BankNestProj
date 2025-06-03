using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Complaint 
    {
        public Guid Id { get; init; }  = Guid.NewGuid();
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public required string CreatedBy { get; set; }
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = default!;
        public required string ComplaintTitle { get; set; }
        public required string ComplaintDescription { get; set; }
        public string Response {  get; set; } = string.Empty;
        public ICollection<ComplaintChatMessage> Messages { get; set; } = [];
    }
}
