using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Dto
{
    public record ComplaintDto(Guid Id, DateTime DateCreated, string CreatedBy, Guid AccountId,string ComplaintTitle, string ComplaintDescription, string Response
);
    public record CreateComplaintDto
    {
        [Required]
        public Guid AccountId { get; set; }
        [Required]
        [StringLength(100,MinimumLength = 3,ErrorMessage = "Enter A Valid Title")]
        public required string ComplaintTitle { get; set; }
        [Required]
        [StringLength(1000, MinimumLength = 4, ErrorMessage = "Enter A Valid Description")]
        public required string ComplaintDescription { get; set; }
    }
    public record ReplyComplaintDto
    {
        [Required]
        public Guid ComplaintId { get; set; }
        [Required]
        public Guid accountOfficerId { get; set; }
        [Required]
        [StringLength(1000, MinimumLength = 2,ErrorMessage = "Enter A Valid Response")]
        public required string Response { get; set; }
    }


}
