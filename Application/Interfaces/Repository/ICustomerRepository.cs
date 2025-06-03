using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Paging;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface ICustomerRepository
    {
        Task CreateCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        Task<Customer?> GetCustomer(Expression<Func<Customer, bool>> expression);
        Task<PagedList<Customer>> GetAllCustomers(PageRequest request,Expression<Func<Customer,bool>> expression);
        Task<int> GetCustomerCount();
    }
}
