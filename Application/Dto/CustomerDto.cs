using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Application.Dto
{
    public record CustomerDto(string FullName,Guid Id, string Address, string Email, string Phone, string NIN, Gender Gender,int Age,string imageUrl);
    public record UpdateCustomerDto
    {
        [Required]
        public required string Email { get; set; }
        [AllowNull]
        public IFormFile? ImageUrl { get; set; }
    }

}
