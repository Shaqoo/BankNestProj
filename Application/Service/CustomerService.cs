using System.Reflection;
using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;

namespace Application.Service
{
    public class CustomerService(ICustomerRepository customerRepository,IAccountRepository accountRepository, IUnitOfWork unitOfWork) : ICustomerService
    {
        public async Task<Result<CustomerDto?>> GetCustomer(string email)
        {
            var customer = await customerRepository.GetCustomer(a => a.Email == email && !a.IsDeleted);
            if (customer == null)
            {
                return new Result<CustomerDto?>
                {
                    Data = null,
                    Message = "Customer Not Found",
                    Status = false
                };
            }
            return new Result<CustomerDto?>
            {
                Status = true,
                Message = "Customer",
                Data = customer.AsDto()
            };
        }

        public async Task<Result<CustomerDto?>> GetCustomerByName(string fullName)
        {
            var customer = await customerRepository.GetCustomer(a => a.FullName == fullName && !a.IsDeleted);
            if (customer == null)
            {
                return new Result<CustomerDto?>
                {
                    Data = null,
                    Message = "Customer Not Found",
                    Status = false
                };
            }
            return new Result<CustomerDto?>
            {
                Status = true,
                Message = "Customer",
                Data = customer.AsDto()
            };
        }

        public async Task<Result<int>> GetCustomerCount()
        {
             var count = await customerRepository.GetCustomerCount();
            return new Result<int>
            {
                Data = count,
                Status = true,
                Message = $"Customer count {count}"
            };
        }

        public async Task<Result<CustomerDto?>> UpdateCustomer(UpdateCustomerDto update)
        {
            var customer = await customerRepository.GetCustomer(a => a.Email == update.Email && !a.IsDeleted);
            if (customer == null)
            {
                return new Result<CustomerDto?>
                {
                    Data = null,
                    Message = "Customer Not Found",
                    Status = false
                };
            }
            if (update.ImageUrl == null || update.ImageUrl.Length == 0)
            {
                return new Result<CustomerDto?>
                {
                    Data = null,
                    Message = "Image Needed",
                    Status = false
                };
            }
            var imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }
            var extension = Path.GetExtension(update.ImageUrl.FileName);

            var fileName = $"{Guid.NewGuid()} {extension}";

            var filePath = Path.Combine(imageFolder, fileName);

            var imageUrl = $"/images/{fileName}";

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await update.ImageUrl.CopyToAsync(stream);
            }
            customer.ImageUrl = imageUrl;
            customerRepository.UpdateCustomer(customer);
             return new Result<CustomerDto?>
            {
                Status = true,
                Message = "Customer",
                Data = customer.AsDto()
            };
        }
    }
}
