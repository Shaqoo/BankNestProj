using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IBankService 
    {
        Task<Result<BankDto?>> OpenBank(CreateBankDto model);
        Task<Result<ICollection<BankDto>>> GetBanks();
        Task<Result<BankDto?>> GetBank(string name);
        Task<Result<BankDto?>> GetBank(Guid Id);
        Task<Result<int>> GetBankCount();

    }
}
