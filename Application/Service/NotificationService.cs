using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;

namespace Application.Service
{
    public class NotificationService(INotificationRepository repository,IUnitOfWork unitOfWork,IUserRepository userRepository) : INotificationService
    {
        public async Task<Result<NotificationDto>> AddNotification(CreateNotificationModel model)
        {
            var notification = new Notification
            {
                Header = model.Header,
                Message = model.Message,
            };
            var users = await userRepository.GetAllUsersAsync();
            foreach (var user in users.ToList())
            {
                var notificationRecipient = new NotificationRecipient
                {
                    NotificationId = notification.Id,
                    UserId = user.Id
                };
                notification.Recipients.Add(notificationRecipient);
                user.Notifications.Add(notificationRecipient);
            }
            await repository.CreateNotification(notification);
            await unitOfWork.SaveAsync();
            return new Result<NotificationDto>
            {
                Data = notification.AsDto(),
                Message = "Notification Created Successfully",
                Status = true
            };
        }

        public async Task<Result<NotificationDto?>> GetNotification(Guid notificationId)
        {
            var notification = await repository.GetNotification(a => a.Id == notificationId);
            if (notification == null)
            {
                return new Result<NotificationDto?>
                {
                    Data = null,
                    Message = "Notification With Id Not Found",
                    Status = false
                };
            }
            return new Result<NotificationDto?>
            {
                Data = notification.AsDto(),
                Message = "Notification",
                Status = true
            };
        }
    }
}
