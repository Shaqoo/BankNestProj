using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.Repository;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence.Repositories
{
    public class ComplaintRepository(BankNestContext context) : IComplaintRepository
    {
        public async Task<Complaint?> Complaint(Expression<Func<Complaint, bool>> expression)
        {
            return await context.Complaints.AsNoTracking().Include(a => a.Account).FirstOrDefaultAsync(expression);
        }

        public async Task CreateComplaint(Complaint complaint)
        {
             await context.Complaints.AddAsync(complaint);
        }

        public async Task<ICollection<Complaint>> GetComplaints(Expression<Func<Complaint, bool>> expression)
        {
             return await context.Complaints.Include(a => a.Account).AsNoTracking().Where(expression).ToListAsync();
        }

        public void UpdateComplaint(Complaint complaint)
        {
             context.Complaints.Update(complaint);
        }
    }
}
