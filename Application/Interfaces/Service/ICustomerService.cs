using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface ICustomerService
    {
        Task<Result<CustomerDto?>> GetCustomer(string email);
        Task<Result<CustomerDto?>> GetCustomerByName(string fullName);
        Task<Result<CustomerDto?>> UpdateCustomer(UpdateCustomerDto update);
        Task<Result<int>> GetCustomerCount();
    }
}
