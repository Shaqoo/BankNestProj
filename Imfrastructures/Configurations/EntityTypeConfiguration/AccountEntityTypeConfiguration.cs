using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class AccountEntityTypeConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
             
            builder.ToTable("Accounts");

            builder.HasKey(a => a.Id);
            builder.Property(t => t.Id)
                       .ValueGeneratedOnAdd();

            builder.Property(t => t.IsDeleted)
                   .HasDefaultValue(false);

            builder.HasOne(a => a.AccountType)
                   .WithMany()  
                   .HasForeignKey(a => a.AccountTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.AccountName)
                   .IsRequired()
                   .HasMaxLength(100); 

             
            builder.HasOne(a => a.AccountOfficer)
                   .WithMany(o => o.Accounts) 
                   .HasForeignKey(a => a.AccountOfficerId)
                   .OnDelete(DeleteBehavior.Restrict);  

            builder.HasOne(a => a.Bank)
                   .WithMany(b => b.Accounts) 
                   .HasForeignKey(a => a.BankId)
                   .OnDelete(DeleteBehavior.Restrict);

             
            builder.Property(a => a.TransactionPin)
                   .IsRequired();

            
            builder.Property(a => a.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(20);  

          
            builder.HasMany(a => a.Complaints)
                   .WithOne(c => c.Account)
                   .HasForeignKey(c => c.AccountId);

             
            builder.HasMany(a => a.Transactions)
                   .WithOne(t => t.Account)
                   .HasForeignKey(t => t.AccountId);

            builder.HasMany(a => a.Loans)
                   .WithOne(t => t.Account)
                   .HasForeignKey(t => t.AccountId);
        }

}
}
