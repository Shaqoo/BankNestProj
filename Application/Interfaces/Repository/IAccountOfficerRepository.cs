using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IAccountOfficerRepository
    {
        Task CreateAccountOfficer(AccountOfficer officer);
        void UpdateAccountOfficer(AccountOfficer officer);
        Task<ICollection<AccountOfficer>> GetAll(Guid bankId);
        Task<ICollection<AccountOfficer>> GetAll();
        Task<AccountOfficer?> GetAccountOfficer(Expression<Func<AccountOfficer, bool>> expression);
    }
}
