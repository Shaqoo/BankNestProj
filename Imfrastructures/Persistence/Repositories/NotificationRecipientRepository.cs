using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.Repository;
using Application.Paging;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence.Repositories
{
    public class NotificationRecipientRepository(BankNestContext context) : INotificationRecipientRepository
    {
        public async Task<NotificationRecipient?> GetNotification(Guid userId,Guid notificationId)
        {
             return await context.NotificationRecipients.AsNoTracking().Include(a => a.Notification).FirstOrDefaultAsync(x => x.UserId == userId && x.Id == notificationId);
        }

        public async Task<PagedList<NotificationRecipient>?> GetNotifications(Guid userId, PageRequest request)
        {
            try
            {
                var query = context.NotificationRecipients.AsNoTracking().Where(a => a.UserId == userId).AsQueryable();
                var items = await query.OrderBy(x => x.Notification.DateCreated).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
                return new PagedList<NotificationRecipient>
                {
                    Items = items,
                    PageSize = request.PageSize,
                    Page = request.Page,
                    TotalItems = await query.CountAsync()
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<ICollection<NotificationRecipient>?> GetNotifications(Guid userId)
        {
             return await context.NotificationRecipients.AsNoTracking().Include(a => a.Notification).Where(a => a.UserId == userId).ToListAsync();
        }

        public async Task<PagedList<NotificationRecipient>?> GetUnreadNotifications(Guid userId, PageRequest request)
        {
            try
            {
                var query = context.NotificationRecipients.AsNoTracking().Where(a => a.UserId == userId && !a.IsRead).AsQueryable();
                var items = await query.OrderBy(x => x.Notification.DateCreated).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
                return new PagedList<NotificationRecipient>
                {
                    Items = items,
                    PageSize = request.PageSize,
                    Page = request.Page,
                    TotalItems = await query.CountAsync()
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task MarkAsRead(Guid userId, Guid notificationId)
        {
            var notification = await context.NotificationRecipients.FirstOrDefaultAsync(a => a.UserId == userId && a.Id == notificationId);
            if (notification == null)
            {
                return;
            }
            notification.IsRead = true;
            notification.DateRead = DateTime.UtcNow;
            context.NotificationRecipients.Update(notification);
            context.SaveChanges();
        }
        public async Task MarkAllAsRead(Guid userId)
        {
            var user = await context.Users.FirstAsync(a => a.Id == userId);
            foreach (var notification in user.Notifications)
            {
                notification.IsRead = true;
                notification.DateRead = DateTime.UtcNow;
                context.NotificationRecipients.Update(notification);
                context.SaveChanges();
            }
        }

    }
}
