using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class AccountOfficerEntityTypeConfiguration : IEntityTypeConfiguration<AccountOfficer>
    {
        public void Configure(EntityTypeBuilder<AccountOfficer> builder)
        {
            builder.ToTable("AccountOfficers");

            builder.HasKey(ao => ao.Id);

            builder.Property(ao => ao.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.IsDeleted)
                   .HasDefaultValue(false);

            builder.Property(ao => ao.FullName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(ao => ao.Email)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(ao => ao.Gender)
                   .HasConversion<string>()
                   .IsRequired();

            builder.HasOne(ao => ao.Bank)
                   .WithMany(b => b.AccountOfficers) 
                   .HasForeignKey(ao => ao.BankId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(ao => ao.Accounts)
                   .WithOne(a => a.AccountOfficer)
                   .HasForeignKey(a => a.AccountOfficerId)
                   .OnDelete(DeleteBehavior.Restrict);
        
    }
    }
}
