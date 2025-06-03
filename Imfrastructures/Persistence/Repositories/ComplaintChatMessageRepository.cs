using Application.Interfaces.Repository;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructures.Persistence.Repositories
{
    public class ComplaintChatMessageRepository(BankNestContext context) : IComplaintChatMessageRepository
    {
        public async Task<ComplaintChatMessage?> GetComplaintChatMessage(Expression<Func<ComplaintChatMessage, bool>> expression)
        {
             var message = await context.Set<ComplaintChatMessage>().FirstOrDefaultAsync(expression);
             return message;
        }

        public async Task<ICollection<ComplaintChatMessage>> GetComplaintChatMessages(Expression<Func<ComplaintChatMessage, bool>> expression)
        {
             var messages = await context.Set<ComplaintChatMessage>().AsNoTracking().Where(expression).ToListAsync();
            return messages;
        }

        public void MarkAsRead(ComplaintChatMessage message)
        {
             context.Set<ComplaintChatMessage>().Update(message);
             context.SaveChanges();
        }

        public async Task SendAMessage(ComplaintChatMessage complaint)
        {
             await context.Set<ComplaintChatMessage>().AddAsync(complaint);
        }
    }
}
