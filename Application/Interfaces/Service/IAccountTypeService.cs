using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IAccountTypeService
    {
        Task<Result<AccountTypeDto?>> CreateAccountType(CreateAccountTypeModel model);
        Task<Result<AccountTypeDto?>> GetAccountType(string name);
        Task<Result<AccountTypeDto?>> GetAccountType(Guid id);
        Task<Result<ICollection<AccountTypeDto>>> GetAllAccountTypes();

    }
}
