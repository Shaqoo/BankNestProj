using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IBankRepository 
    {
        Task CreateBank(Bank bank);
        Task<Bank?> GetBank(Expression<Func<Bank, bool>> expression);
        Task<ICollection<Bank>> GetAllBanks();
    }
}
