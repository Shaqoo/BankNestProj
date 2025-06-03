using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Dto
{
    public record AccountTypeDto
    (Guid Id,string Name,string Description,decimal OpeningBalance,decimal DailyLimit,decimal MinimumBalance,decimal MaximumBalance);
    public record CreateAccountTypeModel
    {
        [Required]
        [StringLength(20,MinimumLength = 4, ErrorMessage = "Enter A Valid Name")]
        public required string Name { get; set; }
        [Required]
        [StringLength(100,MinimumLength = 10, ErrorMessage = "Enter A Valid Description")]
        public required string Description { get; set; }
        [Required]
        [Range(0.00,100000, ErrorMessage = "Enter A Valid Amount")]
        public decimal OpeningBalance { get; set; }
        [Required]
        [Range(0.00, 10000000, ErrorMessage = "Enter A Valid Amount")]
        public decimal DailyLimit { get; set; }
        [Required]
        [Range(0.00, 100, ErrorMessage = "Enter A Valid Amount")]
        public decimal MinimumBalance { get; set; }
        [Required]
        [Range(0.00, 1000000000, ErrorMessage = "Enter A Valid Amount")]
        public decimal MaximumBalance { get; set; }
    }

}
