using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Paging;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface INotificationRecipientRepository
    {
        Task<NotificationRecipient?> GetNotification(Guid userId, Guid notificationId);
        Task<PagedList<NotificationRecipient>?> GetNotifications(Guid userId,PageRequest request);
        Task<PagedList<NotificationRecipient>?> GetUnreadNotifications(Guid userId,PageRequest request);
        Task<ICollection<NotificationRecipient>?> GetNotifications(Guid userId);
        Task MarkAsRead(Guid userId,Guid notificationId);
        Task MarkAllAsRead(Guid userId);
    }
}
