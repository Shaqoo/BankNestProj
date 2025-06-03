using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.Repository;
using Application.Paging;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence.Repositories
{
    public class CustomerRepository(BankNestContext context) : ICustomerRepository
    {
        public async Task CreateCustomer(Customer customer)
        {
             await context.Customers.AddAsync(customer);
        }

        public async Task<PagedList<Customer>> GetAllCustomers(PageRequest request, Expression<Func<Customer, bool>> expression)
        {
             var query = context.Customers.AsNoTracking().Where(expression).AsQueryable();
             var items = await query.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
            return new PagedList<Customer>
            {
                Items = items,
                PageSize = request.PageSize,
                Page = request.Page,
                TotalItems = query.Count()
            };
        }
        public async Task<int> GetCustomerCount()
        {
            var customers = await context.Customers.AsNoTracking().Where(a => !a.IsDeleted).ToListAsync();
            return customers.Count();
        }

        public async Task<Customer?> GetCustomer(Expression<Func<Customer, bool>> expression)
        {
             return await context.Customers.AsNoTracking().Include(a => a.Account).FirstOrDefaultAsync(expression);
        }

        public void UpdateCustomer(Customer customer)
        {
             context.Customers.Update(customer);
             context.SaveChanges();
        }
    }
}
