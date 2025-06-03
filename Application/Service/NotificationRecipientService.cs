using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Application.Paging;

namespace Application.Service
{
    public class NotificationRecipientService(INotificationRecipientRepository recipientRepository, IUserRepository userRepository) : INotificationRecipientService
    {
        public async Task<Result<NotificationRecipientDto?>> GetNotification(Guid notificationId, Guid userId)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<NotificationRecipientDto?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            var notification = await recipientRepository.GetNotification(userId,notificationId);
            if (notification == null)
            {
                return new Result<NotificationRecipientDto?>
                {
                    Data = null,
                    Message = "Notification Not Found",
                    Status = false
                };
            }
            return new Result<NotificationRecipientDto?>
            {
                Data = notification.NotificationRecipientAsDto(),
                Status = true,
                Message = "NOTIFICATION"
            };
        }

        public async Task<Result<PagedList<NotificationRecipientDto>?>> GetNotifications(Guid userId, PageRequest request)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<PagedList<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            var notifications = await recipientRepository.GetNotifications(userId,request);
            if(notifications is null)
            {
                return new Result<PagedList<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "Enter A Valid PageSize And PageNumber || No Notification",
                    Status = false
                };
            }
            return new Result<PagedList<NotificationRecipientDto>?>
            {
                Data = new PagedList<NotificationRecipientDto>
                {
                    Items = notifications.Items.Select(a => a.NotificationRecipientAsDto()).ToList(),
                    Page = notifications.Page,
                    PageSize = request.PageSize,
                    TotalItems = notifications.TotalItems,
                },
                Message = "Notifications",
                Status = true
            };
        }

        public async Task<Result<ICollection<NotificationRecipientDto>?>> GetNotifications(Guid userId)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<ICollection<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            var notifications = await recipientRepository.GetNotifications(userId);
            if(notifications is null)
            {
                return new Result<ICollection<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "No Notification Has Been Added",
                    Status= false
                };
            }
            return new Result<ICollection<NotificationRecipientDto>?>
            {
                Data = notifications.Select(a => a.NotificationRecipientAsDto()).ToList(),
                Message = "Notifications",
                Status = true
            };
        }

        public async Task<Result<PagedList<NotificationRecipientDto>?>> GetUnreadNotifications(Guid userId, PageRequest request)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<PagedList<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            var notifications = await recipientRepository.GetUnreadNotifications(userId, request);
            if (notifications is null)
            {
                return new Result<PagedList<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "Enter A Valid PageSize And PageNumber || No Notification",
                    Status = false
                };
            }
            return new Result<PagedList<NotificationRecipientDto>?>
            {
                Data = new PagedList<NotificationRecipientDto>
                {
                    Items = notifications.Items.Select(a => a.NotificationRecipientAsDto()).ToList(),
                    Page = notifications.Page,
                    PageSize = request.PageSize,
                    TotalItems = notifications.TotalItems,
                },
                Message = "Notifications",
                Status = true
            };
        }

        public async Task<Result<ICollection<NotificationRecipientDto>?>> GetUnreadNotifications(Guid userId)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<ICollection<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            var notifications = await recipientRepository.GetNotifications(userId);
            if (notifications is null)
            {
                return new Result<ICollection<NotificationRecipientDto>?>
                {
                    Data = null,
                    Message = "No Notification Has Been Added",
                    Status = false
                };
            }
            return new Result<ICollection<NotificationRecipientDto>?>
            {
                Data = notifications.Select(a => a.NotificationRecipientAsDto()).Where(a => !a.IsRead).ToList(),
                Message = "Notifications",
                Status = true
            };
        }

        public async Task<Result<string?>> MarkAllAsRead(Guid userId)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<string?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            await recipientRepository.MarkAllAsRead(userId);
            return new Result<string?>
            {
                Data = "Notifications All Marked As Read",
                Message = "Notifications All Marked As Read",
                Status = true
            };
        }

        public async Task<Result<NotificationRecipientDto?>> MarkAsRead(Guid notificationId, Guid userId)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                return new Result<NotificationRecipientDto?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }
            var notification = await recipientRepository.GetNotification(userId, notificationId);
            if (notification == null)
            {
                return new Result<NotificationRecipientDto?>
                {
                    Data = null,
                    Message = "Notification Not Found",
                    Status = false
                };
            }
            notification.IsRead = true;
            notification.DateRead = DateTime.UtcNow;
            await recipientRepository.MarkAsRead(userId, notificationId);
            return new Result<NotificationRecipientDto?>
            {
                Data = notification.NotificationRecipientAsDto(),
                Status = true,
                Message = "NOTIFICATION"
            };
        }
    }
}
