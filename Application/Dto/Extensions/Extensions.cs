using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;
using Domain.Entities;

namespace Application.Dto.Extensions
{
    public static class Extensions
    {
        public static NotificationDto AsDto(this Notification notification)
        {
            return new NotificationDto(notification.Id, notification.Header, notification.Message, notification.DateCreated);
        }
        public static NotificationRecipientDto NotificationRecipientAsDto(this NotificationRecipient recipient)
        {
            return new NotificationRecipientDto(recipient.Id, recipient.IsRead,recipient.DateRead,recipient.Notification.Message,recipient.Notification.Header,recipient.Notification.DateCreated);
        }
       
        public static RoleDto AsDto(this Role role)
        {
            return new RoleDto(role.Id, role.Name, role.Description);
        }
        public static UserDto AsDto(this User user)
        {
            var roles = user.UserRoles.ToList();
            if (roles.Count == 0)
            {
                return null!;
            }
            var roleName = roles[0].Role.Name;
            return new UserDto(user.Id, user.Email, user.LastLoggedIn, user.UserName,roleName,user.IsTwoFactorEnabled);
        }
        public static AccountDto AsDto(this Account account)
        {
            return new AccountDto
            {
                AccountName = account.AccountName,
                AccountNumber = account.AccountNumber,
                Id = account.Id,
                AccountOfficerId = account.AccountOfficerId,
                AccountTypeId = account.AccountTypeId,
                BankId = account.BankId,
                CustomerId = account.CustomerId,
            };
        }
        public static CustomerDto AsDto(this Customer customer)
        {
            int age = DateTime.Today.Year - customer.DateOfBirth.Year;
            if (DateTime.Today.Month < customer.DateOfBirth.Month)
                age--;
            return new CustomerDto(customer.FullName,customer.Id,customer.Address,customer.Email,customer.Phone,customer.NIN,customer.Gender,age,customer.ImageUrl!);
        }
        public static TransactionDto AsDto(this Transaction transaction)
        {
            return new TransactionDto(transaction.AccountId, transaction.Narration, transaction.ReferenceNumber, transaction.Amount, transaction.TransactionType, transaction.Status, transaction.DateCreated, RecipientAccount: transaction.RecipientAccount);
        }
        public static BankDto AsDto(this Bank bank)
        {
            return new BankDto(bank.Id, bank.Name, bank.Location, bank.DateCreated,bank.LogoUrl!);
        }
        public static ComplaintDto AsDto(this  Complaint complaint)
        {
            return new ComplaintDto(complaint.Id, complaint.DateCreated, complaint.CreatedBy, complaint.AccountId, complaint.ComplaintTitle, complaint.ComplaintDescription, complaint.Response);
        }
    }
}
