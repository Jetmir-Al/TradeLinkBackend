using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Notifications;

namespace TradeLinkBackend.Repositories.Notifications.Intefaces;

public interface INotificationRepository
{
    /// <summary>
    /// Fetches notifications where TenantId == tenantId and (UserId == null || UserId == userId), ordered newest first, with optional Category and UnreadOnly filters.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<Notification>> GetUserNotificationsAsync(Guid tenantId, Guid userId, NotificationFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Powers the red unread counter badge on the Top Navbar bell icon.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> GetUnreadCountAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);
    /// <summary>
    /// Fetches a single notification before marking it read.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Marks an individual notification IsRead = true when clicked
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task MarkAsReadAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Bulk updates (ExecuteUpdateAsync) all unread notifications for the user/tenant when clicking "Mark all as read".
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task MarkAllAsReadAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);
    /// <summary>
    /// Dispatches real-time workflow alerts (PO submitted for approval, Shipment out for delivery, RFQ quote received, Invoice overdue).
    /// </summary>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Notification notification, CancellationToken cancellationToken);

}
