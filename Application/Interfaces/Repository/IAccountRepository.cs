using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Paging;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IAccountRepository
    {
        Task CreateAccount(Account account);
        void UpdateAccount(Account account);
        Task<Account?> GetAccount(Expression<Func<Account, bool>> expression);
        Task<ICollection<Account>> GetAccounts(Expression<Func<Account, bool>> expression);
        Task<PagedList<Account>> GetAllAccounts(Expression<Func<Account,bool>> expression, PageRequest request);
    }
}
