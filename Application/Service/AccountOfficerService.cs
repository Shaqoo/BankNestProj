using System.Text;
using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;
using Konscious.Security.Cryptography;

namespace Application.Service
{
    public class AccountOfficerService(IUnitOfWork unitOfWork, IAccountOfficerRepository accountOfficerRepository, IAccountRepository accountRepository,IUserRepository userRepository,IRoleRepository roleRepository,IBankRepository bankRepository) : IAccountOfficerService
    {
        public async Task<Result<AccountOfficerDto?>> CreateAccountOfficer(CreateAccountOfficerDto model)
        {
            var check = await userRepository.CheckIfExistsAsync(a => a.Email == model.Email);
            if (check)
            {
                return new Result<AccountOfficerDto?>
                {
                    Data = null,
                    Status = false,
                    Message = $"Email: {model.Email} Already Exists"
                };
            }
            var check2 = await userRepository.CheckIfExistsAsync(a => a.UserName == model.UserName);
            if (check2)
            {
                return new Result<AccountOfficerDto?>
                {
                    Data = null,
                    Status = false,
                    Message = $"UserName: {model.UserName} Already Exists"
                };
            }
            var user = new User
            {
                CreatedBy = model.UserName,
                Email = model.Email,
                HashSalt = Guid.NewGuid().ToString() + Guid.NewGuid().ToString(),
                PasswordHash = model.Password,
                UserName = model.UserName,
            };
            var role = await roleRepository.GetRole(a => a.Name == "App_BankOfficer");
            if (role == null)
            {
                return new Result<AccountOfficerDto?>();
            }
            user.PasswordHash = HashPassword(model.Password, user.HashSalt);
            var userRole = new UserRole
            {
                RoleId = role.Id,
                Role = role,
                User = user,
                UserId = user.Id
            };
            user.UserRoles.Add(userRole);
            role.UserRoles.Add(userRole);
            var bank = await bankRepository.GetBank(a => a.Id == model.BankId);
            if (bank is null)
            {
                return new Result<AccountOfficerDto?>
                {
                    Data = null,
                    Message = "Bank Not Found",
                    Status = false
                };
            }
            var accountOfficer = new AccountOfficer
            {
                CreatedBy = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                BankId = model.BankId,
                Gender = model.Gender,
            };
            await userRepository.CreateUserAsync(user);
            await accountOfficerRepository.CreateAccountOfficer(accountOfficer);
            await unitOfWork.SaveAsync();
            return new Result<AccountOfficerDto?>
            {
                Status = true,
                Data = new AccountOfficerDto(accountOfficer.Id, accountOfficer.FullName, accountOfficer.Email, accountOfficer.Gender, accountOfficer.BankId),
                Message = "ACCOUNT OFFICER Was Created Successfully."
            };
        }
        public string HashPassword(string password, string hashSalt)
        {
            var arrg = new Argon2d(Encoding.UTF8.GetBytes(password));
            arrg.Salt = Encoding.UTF8.GetBytes(hashSalt);
            arrg.Iterations = 10;
            arrg.DegreeOfParallelism = 2;
            arrg.MemorySize = 19000;
            byte[] bytes = arrg.GetBytes(128);
            return Convert.ToBase64String(bytes);
        }

        public async Task<Result<AccountOfficerDto?>> GetAccountOfficer(Guid accountId)
        {
            var account = await accountRepository.GetAccount(x => x.Id == accountId && !x.IsDeleted);
            if (account == null)
            {
                return new Result<AccountOfficerDto?>
                {
                    Data = null,
                    Message = "Account Officer Not Found",
                    Status = false
                };
            }
            var accountOfficer = account.AccountOfficer;
            return new Result<AccountOfficerDto?>
            {
                Status = true,
                Data = new AccountOfficerDto(accountOfficer.Id, accountOfficer.FullName, accountOfficer.Email, accountOfficer.Gender, accountOfficer.BankId),
                Message = "ACCOUNT OFFICER"
            };
        }

        public async Task<Result<AccountOfficerDto?>> GetAccountOfficerById(Guid accountOfficerId)
        {
            var accountOfficer = await accountOfficerRepository.GetAccountOfficer(a =>a.Id == accountOfficerId );
            if (accountOfficer == null)
            {
                return new Result<AccountOfficerDto?>
                {
                    Data = null,
                    Message = "Account Officer Not Found",
                    Status = false
                };
            }
            return new Result<AccountOfficerDto?>
            {
                Status = true,
                Data = new AccountOfficerDto(accountOfficer.Id, accountOfficer.FullName,accountOfficer.Email,accountOfficer.Gender,accountOfficer.BankId),
                Message = "ACCOUNT OFFICER"
            };
        }

        public async Task<Result<ICollection<AccountDto>>> GetAccounts(Guid accountOfficerId)
        {
            var accounts = await accountRepository.GetAccounts(a => a.AccountOfficerId == accountOfficerId && !a.IsDeleted);
            if(accounts.Count == 0)
            {
                return new Result<ICollection<AccountDto>>
                {
                    Message = "No Account Has Been Allocated"
                };
            }
            return new Result<ICollection<AccountDto>>
            {
                Data = accounts.Select(a => a.AsDto()).ToList(),
                Status = true,
                Message = "Accounts"
            };
        }

        public async Task<Result<int>> GetAccountOfficersCount()
        {
            var count = await accountOfficerRepository.GetAll();
            return new Result<int>
            {
                Data = count.Count,
                Status = true,
                Message = "The Total Account Officers Count is "+count.Count
            };

        }

        public async Task<Result<AccountOfficerDto?>> GetAccountOfficer(string email)
        {
            var accountOfficer = await accountOfficerRepository.GetAccountOfficer(x => x.Email == email && !x.IsDeleted);
            if (accountOfficer == null)
            {
                return new Result<AccountOfficerDto?>
                {
                    Data = null,
                    Message = "Account Officer Not Found",
                    Status = false
                };
            }
            return new Result<AccountOfficerDto?>
            {
                Status = true,
                Data = new AccountOfficerDto(accountOfficer.Id,accountOfficer.FullName, accountOfficer.Email, accountOfficer.Gender, accountOfficer.BankId),
                Message = "ACCOUNT OFFICER"
            };
        }

        public async Task<Result<ICollection<AccountOfficerDto>>> GetAll()
        {
             var officers = await accountOfficerRepository.GetAll();
            return new Result<ICollection<AccountOfficerDto>>
            {
                Data = officers.Select(a => new AccountOfficerDto(a.Id,a.FullName,a.Email,a.Gender,a.BankId)).ToList(),
                Message = "Account Officers",
                Status = true
            };
        }
    }
}
