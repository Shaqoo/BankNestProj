using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;
using Application.Paging;

namespace Application.Interfaces.Service
{
    public interface INotificationRecipientService
    {
        Task<Result<PagedList<NotificationRecipientDto>?>> GetNotifications(Guid userId,PageRequest request);
        Task<Result<ICollection<NotificationRecipientDto>?>> GetNotifications(Guid userId);
        Task<Result<NotificationRecipientDto?>> MarkAsRead(Guid notificationId,Guid userId);
        Task<Result<PagedList<NotificationRecipientDto>?>> GetUnreadNotifications(Guid userId,PageRequest request);
        Task<Result<ICollection<NotificationRecipientDto>?>> GetUnreadNotifications(Guid userId);
        Task<Result<NotificationRecipientDto?>> GetNotification(Guid notificationId, Guid userId);
        Task<Result<string?>> MarkAllAsRead(Guid userId);
    }
}
