using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Dto
{
    public record NotificationDto(Guid Id,string Header,string Message,DateTime DateCreated);
     
    public record CreateNotificationModel
    {
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Enter A Valid Header")]
        public required string Header { get; set; }
        [Required]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Enter A Valid Header")]
        public required string Message { get; set; }
    }


}
