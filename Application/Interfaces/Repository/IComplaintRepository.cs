using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IComplaintRepository
    {
        Task CreateComplaint(Complaint complaint);
        void UpdateComplaint(Complaint complaint);
        Task<Complaint?> Complaint(Expression<Func<Complaint,bool>> expression);
        Task<ICollection<Complaint>> GetComplaints(Expression<Func<Complaint,bool>> expression);
    }
}
