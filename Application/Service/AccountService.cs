using System.Text;
using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Application.Service.Send;
using Domain.Entities;
using Konscious.Security.Cryptography;

namespace Application.Service
{
    public class AccountService(IUnitOfWork unitOfWork, IUserRepository userRepository, IAccountRepository accountRepository, ICustomerRepository customerRepository, IAccountOfficerRepository accountOfficerRepository, IRoleRepository roleRepository, IAccountTypeRepository accountTypeRepository, IBankRepository bankRepository, SendMessage sendMessage) : IAccountService
    {
        public async Task<Result<AccountDto?>> GetAccount(Guid accountId)
        {
            var account = await accountRepository.GetAccount(x => x.Id == accountId);
            if (account == null)
            {
                return new Result<AccountDto?>
                {
                    Data = null,
                    Status = false,
                    Message = "Account Not Found"
                };
            }
            return new Result<AccountDto?>
            {
                Message = "ACCOUNT",
                Status = true,
                Data = account.AsDto()
            };
        }

        public async Task<Result<AccountDto?>> GetAccountByAccountNumber(string accountNumber)
        {
            var account = await accountRepository.GetAccount(x => x.AccountNumber == accountNumber);
            if (account == null)
            {
                return new Result<AccountDto?>
                {
                    Data = null,
                    Status = false,
                    Message = "Account Not Found"
                };
            }
            return new Result<AccountDto?>
            {
                Message = "ACCOUNT",
                Status = true,
                Data = account.AsDto()
            };
        }

        public async Task<Result<AccountDto?>> GetAccountByCustomerId(Guid customerId)
        {
            var account = await accountRepository.GetAccount(x => x.CustomerId == customerId);
            if (account == null)
            {
                return new Result<AccountDto?>
                {
                    Data = null,
                    Status = false,
                    Message = "Account Not Found"
                };
            }
            return new Result<AccountDto?>
            {
                Message = "ACCOUNT",
                Status = true,
                Data = account.AsDto()
            };
        }
        public string GenerateAccountNumber()
        {
            string accNo = "78";
            Random random = new Random();
            for (int i = 0; i < 8; i++)
            {
                accNo += random.Next(0, 9);
            }
            return accNo;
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
        public async Task<AccountOfficer?> GetNextOfficer(Guid bankId)
        {
            int currentIndex = 0;
            var officers = await accountOfficerRepository.GetAll(bankId);
            if (officers.Count == 0)
            {
                return null;
            }
            var listOfficers = officers.ToList();
            AccountOfficer officer = listOfficers[currentIndex];
            currentIndex = (currentIndex + 1) % listOfficers.Count;
            return officer;
        }
        public async Task<Result<UserDto?>> OpenAccount(CreateAccountModel model)
        {
            var check = await userRepository.CheckIfExistsAsync(a => a.Email == model.Email);
            if (check)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Status = false,
                    Message = $"Email: {model.Email} Already Exists"
                };
            }
            var check2 = await userRepository.CheckIfExistsAsync(a => a.UserName == model.UserName);
            if (check2)
            {
                return new Result<UserDto?>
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
            var rng = new Random();

            var verificationToken = rng.Next(100000, 999999).ToString();
            user.EmailVerificationToken = verificationToken;
            user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddMinutes(20);
            user.EmailVerified = false;
            var role = await roleRepository.GetRole(a => a.Name == "App_Customer");
            if (role == null)
            {
                return new Result<UserDto?>();
            }
            user.PasswordHash = HashPassword(model.Password, user.HashSalt);


            string emailBody = $"Your verification code is: {verificationToken}. It expires in 20 minutes.";
            sendMessage.SendMail("Verify Your Email", emailBody, model.Email);
            var userRole = new UserRole
            {
                RoleId = role.Id,
                UserId = user.Id
            };
            user.UserRoles.Add(userRole);
            role.UserRoles.Add(userRole);
            model.DateOfBirth = DateTime.SpecifyKind(model.DateOfBirth, DateTimeKind.Utc);
            var customer = new Customer
            {
                Address = model.Address,
                BVN = model.BVN,
                Email = model.Email,
                FullName = model.FullName,
                NIN = model.NIN,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                CreatedBy = user.Id.ToString(),
                ModifiedBy = user.Id.ToString()
            };
            if (model.ImageUrl != null)
            {
                var imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(imageFolder))
                {
                    Directory.CreateDirectory(imageFolder);
                }
                var extension = Path.GetExtension(model.ImageUrl.FileName);

                var fileName = $"{Guid.NewGuid()} {extension}";

                var filePath = Path.Combine(imageFolder, fileName);

                var imageUrl = $"/images/{fileName}";

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageUrl.CopyToAsync(stream);
                }
                customer.ImageUrl = imageUrl;
            }
            string accountNum = "";
            int retryCount = 0;
            while (retryCount < 10)
            {
                accountNum = GenerateAccountNumber();
                var valid = await accountRepository.GetAccount(a => a.AccountNumber == accountNum);
                if (valid is null) break;
                retryCount++;
            }
            if (retryCount >= 10)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "Failed to generate unique account number. Please try again.",
                    Status = false
                };
            }

            var accountType = await accountTypeRepository.GetAccountType(a => a.Id == model.AccountTypeId);
            if (accountType is null)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "AccountType Not Found",
                    Status = false
                };
            }
            var bank = await bankRepository.GetBank(a => a.Id == model.BankId);
            if (bank is null)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "Bank Not Found",
                    Status = false
                };
            }
            var accountOfficer = await GetNextOfficer(model.BankId);
            if (accountOfficer is null)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "No Account Officer Was Found",
                    Status = false
                };
            }
            var account = new Account
            {
                AccountName = model.FullName,
                AccountNumber = accountNum,
                AccountTypeId = model.AccountTypeId,
                BankId = model.BankId,
                AccountOfficerId = accountOfficer.Id,
                TransactionPin = model.TransactionPin,
                CustomerId = customer.Id,
                CreatedBy = model.Email,
                ModifiedBy = model.FullName,
            };
            await userRepository.CreateUserAsync(user);
            await customerRepository.CreateCustomer(customer);
            await accountRepository.CreateAccount(account);
            await unitOfWork.SaveAsync();
            sendMessage.SendMail("Registration Successful", $"You've Successfully Registered As A New User\nYour Account Number Is {accountNum}", model.Email);
            string message = $@"Hello {customer.FullName},

✅ Your new account  has been successfully created.

🧾 Account Details:
- Account Name: {account.AccountName}
- Account Number: {account.AccountNumber}
- Account Type: {accountType.Name}
- Date Created: {account.DateCreated:yyyy-MM-dd HH:mm:ss} UTC

This account allows you to transact, save, and manage your funds in This Bank. You can now send and receive money in this currency.

🚫 Note: You can only have one account per currency. If you need to change your account type, please contact customer service.

Thank you for choosing BankNest.

— BankNest Team
"; await sendMessage.SendEmailWithEmbeddedTextAsync(customer.Email, "ACCOUNTCREATION", message);
            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Message = $"You've Successfully Registered As A New User\nYour Account Number Is {accountNum}",
                Status = true
            };
        }

        public async Task<Result<ICollection<AccountDto>>> GetAccounts()
        {
            var accounts = await accountRepository.GetAccounts(a => !a.IsDeleted);
            return new Result<ICollection<AccountDto>>
            {
                Data = accounts.Select(a => a.AsDto()).ToList(),
                Message = "Accounts",
                Status = true
            };
        }

    }
}
