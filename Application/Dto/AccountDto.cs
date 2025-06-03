using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.NewFolder;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.Diagnostics.CodeAnalysis;

namespace Application.Dto
{
    public record AccountDto
    {
        public Guid Id { get; set; }
        public Guid AccountTypeId { get; set; }
        public required string AccountName { get; set; }
        public Guid CustomerId { get; set; }
        public Guid AccountOfficerId { get; set; }
        public Guid BankId { get; set; }
        public required string AccountNumber { get; set; }
        public Guid CurrencyId { get; set; }
    }
    public record CreateAdditionalAccountModel
    {
        [Required]
        public Guid CustomerId { get; set; }
        [Required]
        public Guid BankId { get; set; }
        [Required]
        public Guid CurrencyId { get; set; }
        [Required]
        public Guid AccountTypeId { get; set; }
        [Required]
        [Range(1000, 9999, ErrorMessage = "Enter A Valid Four Digit Pin")]
        public int TransactionPin { get; set; }
    }

    public record CreateAccountModel
    {
        [Required]
        [MaxLength(40)]
        public required string UserName { get; set; }
        [Required]
        [MaxLength(15)]
        [MinLength(8)]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-={}\[\]|\\:;'"",.<>/?-]).+$",ErrorMessage ="Your Password Must be between 8 and 15 characters\nThe Characters Must Consist Of At Least One Uppercase,Lowercase,Numeral and Special Characters.!")]
        public required string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Password Does Not Match The Original Password")]
        public required string ConfirmPassword { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Enter A Valid Email")]
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        [Required]
        [StringLength(50,MinimumLength = 5,ErrorMessage = "Enter A Valid Name")]
        public required string FullName { get; set; }
        [Required]
        [StringLength(50,MinimumLength = 5,ErrorMessage = "Enter A Valid Address")]
        public required string Address { get; set; }
        [Required]
        [DataType(DataType.PhoneNumber)]
        [StringLength(14,MinimumLength = 10,ErrorMessage = "Enter A Valid PhoneNumber")]
        public required string Phone { get; set; }
        [Required]
        [StringLength(14,MinimumLength = 10,ErrorMessage = "Enter A Valid NIN")]
        public required string NIN { get; set; }
        [Required]
        [StringLength(14, MinimumLength = 10, ErrorMessage = "Enter A Valid BVN")]
        public required string BVN { get; set; }
        [Required]
        [EnumDataType(typeof(Gender),ErrorMessage = "Enter A Valid Gender")]
        public Gender Gender { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        [MinimumAgeValidation(18)]
        public DateTime DateOfBirth { get; set; }
        [AllowNull]
        public IFormFile? ImageUrl { get; set; }
        [Required]
        public Guid BankId { get; set; }
        [Required]
        public Guid CurrencyId { get; set; }
        [Required]
        public Guid AccountTypeId { get; set; }
        [Required]
        [Range(1000,9999,ErrorMessage = "Enter A Valid Four Digit Pin")]
        public int TransactionPin { get; set; }
    }
}
