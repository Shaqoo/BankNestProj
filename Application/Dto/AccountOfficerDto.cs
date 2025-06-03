using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;

namespace Application.Dto
{
    public record AccountOfficerDto(Guid id,string FullName,string Email,Gender Gender,Guid BankId);
    public record CreateAccountOfficerDto
    {
        [Required]
        [MaxLength(40)]
        public required string UserName { get; set; }
        [Required]
        [MaxLength(15)]
        [MinLength(8)]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-={}\[\]|\\:;'"",.<>/?-]).+$", ErrorMessage = "Your Password Must be between 8 and 15 characters\nThe Characters Must Consist Of At Least One Uppercase,Lowercase,Numeral and Special Characters.!")]
        public required string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password Does Not Match The Original Password")]
        public required string ConfirmPassword { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Enter A Valid Email")]
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Enter A Valid Name")]
        public required string FullName { get; set; }
        [Required]
        public Guid BankId { get; set; }
        [Required]
        [EnumDataType(typeof(Gender), ErrorMessage = "Enter A Valid Gender")]
        public Gender Gender { get; set; }
    }
}
