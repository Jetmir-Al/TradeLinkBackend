using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Repositories.Notifications.Intefaces;

namespace TradeLinkBackend.Repositories.Notifications.Repository;

public class NotificationRepository(ApplicationDbContext context) : INotificationRepository
{
    public Task AddAsync(Notification notification, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<int> GetUnreadCountAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Notification>> GetUserNotificationsAsync(Guid tenantId, Guid userId, NotificationFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task MarkAllAsReadAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task MarkAsReadAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
