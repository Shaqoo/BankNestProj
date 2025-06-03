using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.Repository;
using Application.Paging;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Infrastructures.Persistence.Repositories
{
    public class NotificationRepository(BankNestContext context) : INotificationRepository
    {
        public async Task CreateNotification(Notification notification)
        {
            await context.Notifications.AddAsync(notification);
        }

        public async Task<Notification?> GetNotification(Expression<Func<Notification,bool>> expression)
        {
             return await context.Notifications.AsNoTracking().FirstOrDefaultAsync(expression);
        }

        public async Task<PagedList<Notification>?> GetNotifications(PageRequest request)
        {
            try
            {
                var query = context.Notifications.AsNoTracking().AsQueryable();
                var items = await query.OrderBy(x => x.DateCreated).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
                return new PagedList<Notification>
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
    }
}
