using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;

namespace Application.Service
{
    public class BankService(IBankRepository bankRepository, IUnitOfWork unitOfWork) : IBankService
    {
        public async Task<Result<BankDto?>> GetBank(string name)
        {
            var bank = await bankRepository.GetBank(a => a.Name == name);
            if (bank == null)
            {
                return new Result<BankDto?>
                {
                    Data = null,
                    Message  = "Bank Not Found",
                    Status = false
                };
            }
            return new Result<BankDto?>
            {
                Data = bank.AsDto(),
                Message = "Bank",
                Status = true
            };
        }

        public async Task<Result<BankDto?>> GetBank(Guid Id)
        {
            var bank = await bankRepository.GetBank(a => a.Id == Id);
            if (bank == null)
            {
                return new Result<BankDto?>
                {
                    Data = null,
                    Message = "Bank Not Found",
                    Status = false
                };
            }
            return new Result<BankDto?>
            {
                Data = bank.AsDto(),
                Message = "Bank",
                Status = true
            };
        }

        public async Task<Result<int>> GetBankCount()
        {
            var count = await bankRepository.GetAllBanks();
            return new Result<int>
            {
                Data = count.Count,
                Message = "The Total Number Of Banks Registered In Bank Nest Is " + count.Count,
                Status = true
            };
        }

        public async Task<Result<ICollection<BankDto>>> GetBanks()
        {
             var banks = await bankRepository.GetAllBanks();
            if(banks.Count is 0)
            {
                return new Result<ICollection<BankDto>>
                {
                    Message = "No Bank Has Been Added",
                    Status = false
                };
            }
            return new Result<ICollection<BankDto>>
            {
                Data = banks.Select(a => a.AsDto()).ToList(),
                Status = true,
                Message = "Banks"
            };
        }

        public async Task<Result<BankDto?>> OpenBank(CreateBankDto model)
        {
            if(model.LogoUrl == null || model.LogoUrl.Length == 0)
            {
                return new Result<BankDto?>
                {
                    Data = null,
                    Status = false,
                    Message = "Bank Logo Required"
                };
            }
            var check = await bankRepository.GetBank(a => a.Name == model.Name);
            if(check == null)
            {
                var logoFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(logoFolder))
                {
                    Directory.CreateDirectory(logoFolder);  
                }
                var extension = Path.GetExtension(model.LogoUrl.FileName);

                var fileName = $"{Guid.NewGuid()} {extension}";
                
                var filePath = Path.Combine(logoFolder, fileName);

                var logoUrl = $"/images/{fileName}";

                using(var stream = new FileStream(filePath,FileMode.Create))
                {
                    await model.LogoUrl.CopyToAsync(stream);    
                }
                var bank = new Bank
                {
                    Location = model.Location,
                    Name = model.Name,
                    LogoUrl = logoUrl
                };
                await bankRepository.CreateBank(bank);
                await unitOfWork.SaveAsync();
                return new Result<BankDto?>
                {
                    Data = bank.AsDto(),
                    Message = "Bank Created Successfully",
                    Status = true
                };
            }
            return new Result<BankDto?>
            {
                Data = null,
                Status = false,
                Message = "Bank Already Exists"
            };
        }
    }
}
