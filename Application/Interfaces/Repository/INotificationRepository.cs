using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Paging;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface INotificationRepository
    {
        Task CreateNotification(Notification notification);
        Task<Notification?> GetNotification(Expression<Func<Notification, bool>> expression);
        Task<PagedList<Notification>?> GetNotifications(PageRequest request);
    }
}
