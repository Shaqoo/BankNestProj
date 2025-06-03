using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string UserName { get; set; }
        public required string PasswordHash { get; set; }
        public required string HashSalt { get; set; }
        public required string Email { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime LastLoggedIn {  get; set; }
        public string TwoFactorCode { get; set; } = string.Empty;
        public DateTime TwoFactorCodeExpiration { get; set; }
        public bool IsTwoFactorEnabled { get; set; }
        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailVerificationTokenExpiry { get; set; }
        public bool EmailVerified { get; set; } = false;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime DateUpdated { get; set; }
        public required string CreatedBy { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public ICollection<UserRole> UserRoles { get; set; } = [];
        public ICollection<NotificationRecipient> Notifications { get; set; } = [];

    }
}
