using Application.Dto;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;

namespace Application.Service
{
    public class AccountTypeService(IAccountTypeRepository accountTypeRepository,IUnitOfWork unitOfWork) : IAccountTypeService
    {
        public async Task<Result<AccountTypeDto?>> CreateAccountType(CreateAccountTypeModel model)
        {
             var check = await accountTypeRepository.GetAccountType(a => a.Name ==  model.Name);
            if (check == null)
            {
                var accountType = new AccountType
                {
                    CreatedBy = "Admin",
                    Description = model.Description,
                    Name = model.Name,
                    DailyLimit = model.DailyLimit,
                    MaximumBalance = model.MaximumBalance,
                    OpeningBalance = model.OpeningBalance,
                    MinimumBalance = model.MinimumBalance,
                };
                await accountTypeRepository.CreateNewAccountType(accountType);
                await unitOfWork.SaveAsync();
                return new Result<AccountTypeDto?>
                {
                    Data = new AccountTypeDto(accountType.Id, accountType.Name, accountType.Description, accountType.OpeningBalance, accountType.DailyLimit, accountType.MinimumBalance, accountType.MaximumBalance),
                    Message = "Account Type Created Successfully",
                    Status = true,
                };
            }
            return new Result<AccountTypeDto?>
            {
                Data = null,
                Message = "Account Type Already Exists",
                Status = false,
            };
        }

        public async Task<Result<AccountTypeDto?>> GetAccountType(string name)
        {
             var accountType = await accountTypeRepository.GetAccountType(a  => a.Name == name);
            if(accountType == null)
            {
                return new Result<AccountTypeDto?>
                {
                    Data = null,
                    Message = "Account Type Does Not Exists",
                    Status = false,
                };
            }
            return new Result<AccountTypeDto?>
            {
                Data = new AccountTypeDto(accountType.Id, accountType.Name, accountType.Description, accountType.OpeningBalance, accountType.DailyLimit, accountType.MinimumBalance, accountType.MaximumBalance),
                Message = "Account Type ",
                Status = true
            };
        }

        public async Task<Result<AccountTypeDto?>> GetAccountType(Guid id)
        {
            var accountType = await accountTypeRepository.GetAccountType(a => a.Id == id);
            if (accountType == null)
            {
                return new Result<AccountTypeDto?>
                {
                    Data = null,
                    Message = "Account Type Does Not Exists",
                    Status = false,
                };
            }
            return new Result<AccountTypeDto?>
            {
                Data = new AccountTypeDto(accountType.Id, accountType.Name, accountType.Description, accountType.OpeningBalance, accountType.DailyLimit, accountType.MinimumBalance, accountType.MaximumBalance),
                Message = "Account Type ",
                Status = true
            };
        }

        public async Task<Result<ICollection<AccountTypeDto>>> GetAllAccountTypes()
        {
            var accountTypes = await accountTypeRepository.GetAllAccountTypes();
            if(accountTypes.Count == 0)
            {
                return new Result<ICollection<AccountTypeDto>>
                {
                    Message = "No AccountType Found",
                    Status = false,
                };
            }
            return new Result<ICollection<AccountTypeDto>>
            {
                Data = accountTypes.Select(a => new AccountTypeDto(a.Id,a.Name,a.Description,a.OpeningBalance,a.DailyLimit,a.MinimumBalance,a.MaximumBalance)).ToArray(),
                Message = "AccountTypes",
                Status = true,
            };
        }
    }
}
