using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence.Context
{
    public class BankNestContext : DbContext
    {
        public BankNestContext(DbContextOptions<BankNestContext> options) : base(options)
        {

        }
        
        public DbSet<ComplaintChatMessage> ComplaintChatMessages => Set<ComplaintChatMessage>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Complaint> Complaints => Set<Complaint>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<AccountOfficer> AccountOfficers => Set<AccountOfficer>();
        public DbSet<Bank> Banks => Set<Bank>();
        public DbSet<NotificationRecipient> NotificationRecipients => Set<NotificationRecipient>();
        public DbSet<AccountType> AccountTypes => Set<AccountType>();
        public DbSet<Loan> Loans => Set<Loan>();    
        public DbSet<LoanRepayment> LoanRepayments => Set<LoanRepayment>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankNestContext).Assembly);
        }
    }
}
