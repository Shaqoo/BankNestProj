using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IAccountTypeRepository
    {
        Task CreateNewAccountType(AccountType accountType);
        Task<AccountType?> GetAccountType(Expression<Func<AccountType, bool>> expression);
        Task<ICollection<AccountType>> GetAllAccountTypes();
    }
}
