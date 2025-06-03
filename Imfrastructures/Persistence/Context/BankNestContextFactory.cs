using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructures.Persistence.Context
{
    public class BankNestContextFactory : IDesignTimeDbContextFactory<BankNestContext>
    {
        public BankNestContext CreateDbContext(string[] args)
        {
            var optionBuilder = new DbContextOptionsBuilder<BankNestContext>();
            optionBuilder.UseNpgsql("Host=localhost;database=BankApp;Username=postgres;Password=Sha@o@;Port=5432;", b =>
    b.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
            return new BankNestContext(optionBuilder.Options);
        }
    }
}
