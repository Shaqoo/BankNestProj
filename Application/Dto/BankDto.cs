using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Application.Dto
{
    public record BankDto(Guid Id, string Name, string Location, DateTime DateCreated,string logoUrl);
    public record CreateBankDto
    {
        [Required]
        [StringLength(30,MinimumLength = 3,ErrorMessage = "Enter A Valid Bank Name")]
        public required string Name { get; set; }
        [Required]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Enter A Valid Bank Address")]
        public required string Location { get; set; }

        public IFormFile? LogoUrl { get; set; }
    }


}
