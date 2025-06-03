using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructures.Configurations.EntityTypeConfiguration
{
    public class AccountTypeEntityTypeConfiguration : IEntityTypeConfiguration<AccountType>
    {
        public void Configure(EntityTypeBuilder<AccountType> builder)
        {
            builder.ToTable("AccountTypes");

            builder.HasKey(at => at.Id);

            builder.Property(at => at.Id)
                   .ValueGeneratedOnAdd(); 

            builder.Property(at => at.CreatedBy)
                   .IsRequired()
                   .HasMaxLength(50);
            
            builder.Property(at => at.IsDeleted)
                   .HasDefaultValue(false);

            
            builder.Property(at => at.Name)
                   .IsRequired()
                   .HasMaxLength(100); 


            builder.Property(at => at.Description)
                   .IsRequired()
                   .HasMaxLength(200);  


            builder.Property(at => at.OpeningBalance)
                   .HasColumnType("decimal(18,2)");  


            builder.Property(at => at.DailyLimit)
                   .HasColumnType("decimal(18,2)");

            
            builder.Property(at => at.MinimumBalance)
                   .HasColumnType("decimal(18,2)");

             
            builder.Property(at => at.MaximumBalance)
                   .HasColumnType("decimal(18,2)");


            builder.HasMany(at => at.Accounts)
                   .WithOne(a => a.AccountType)   
                   .HasForeignKey(a => a.AccountTypeId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
