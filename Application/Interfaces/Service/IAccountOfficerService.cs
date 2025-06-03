using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IAccountOfficerService
    {
        Task<Result<AccountOfficerDto?>> CreateAccountOfficer(CreateAccountOfficerDto model);
        Task<Result<AccountOfficerDto?>> GetAccountOfficer(Guid accountId);
        Task<Result<AccountOfficerDto?>> GetAccountOfficer(string email);
        Task<Result<AccountOfficerDto?>> GetAccountOfficerById(Guid accountOfficerId);
        Task<Result<ICollection<AccountDto>>> GetAccounts(Guid accountOfficerId);
        Task<Result<ICollection<AccountOfficerDto>>> GetAll();
        Task<Result<int>> GetAccountOfficersCount();

    }
}
