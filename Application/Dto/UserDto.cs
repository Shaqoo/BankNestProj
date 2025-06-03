using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public record UserDto(Guid Id,string Email,DateTime LastLoggedIn,string UserName,string RoleName,bool IsTwoFactorEnabled);
    
    public record LoginModel
    {
        [Required]
        [MaxLength(40)]
        public required string Input { get; set; }
        [Required]
        [MaxLength(40)]
        public required string Password { get; set; }
        [Required]
        public required string IpAddress { get; set; }
    }
    public class PasswordResetDto
    {
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string Code { get; set; }
        [Required]
        public required string NewPassword { get; set; }
    }

    public class VerifyTwoFactorModel
    {
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string TwoFactorCode { get; set; }
        [Required]
        public required string IpAddress { get; set; }
    }

}
