using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repository
{
    public interface IComplaintChatMessageRepository
    {
        Task SendAMessage(ComplaintChatMessage complaint);
        Task<ComplaintChatMessage?> GetComplaintChatMessage(Expression<Func<ComplaintChatMessage,bool>> expression);
        Task<ICollection<ComplaintChatMessage>> GetComplaintChatMessages(Expression<Func<ComplaintChatMessage, bool>> expression);
        void MarkAsRead(ComplaintChatMessage message);

    }
}
