using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IAccountService
    {
        Task<Result<UserDto?>> OpenAccount(CreateAccountModel model);
        Task<Result<AccountDto?>> GetAccount(Guid accountId);
        Task<Result<AccountDto?>> GetAccountByCustomerId(Guid customerId);
        Task<Result<AccountDto?>> GetAccountByAccountNumber(string accountNumber);
        Task<Result<ICollection<AccountDto>>> GetAccounts();

    }
}
