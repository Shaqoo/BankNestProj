using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface INotificationService
    {
        Task<Result<NotificationDto>> AddNotification(CreateNotificationModel model);
        Task<Result<NotificationDto?>> GetNotification(Guid notificationId);
    }
}
