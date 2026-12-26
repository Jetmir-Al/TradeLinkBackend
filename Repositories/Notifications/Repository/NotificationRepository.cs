using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Repositories.Common;
using TradeLinkBackend.Repositories.Notifications.Intefaces;

namespace TradeLinkBackend.Repositories.Notifications.Repository;

public class NotificationRepository(ApplicationDbContext context) : INotificationRepository
{
    public async Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(
        Guid tenantId, Guid userId, NotificationFilterParams filter, CancellationToken cancellationToken)
    {
        var page = RepositoryQuery.NormalizePage(filter.Page);
        var pageSize = RepositoryQuery.NormalizePageSize(filter.PageSize);

        var query = context.Notifications
            .AsNoTracking()
            .Where(n => n.TenantId == tenantId
                        && (n.UserId == null || n.UserId == userId)
                        && n.IsDeleted != true);

        if (filter.Category.HasValue)
            query = query.Where(n => n.Category == filter.Category.Value);

        if (filter.UnreadOnly)
            query = query.Where(n => !n.IsRead);

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Skip(RepositoryQuery.Skip(page, pageSize))
            .Take(pageSize)
            .Select(n => new
            {
                n.Id,
                n.Category,
                n.Title,
                n.Message,
                n.ActionUrl,
                n.IsRead,
                n.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(r => new NotificationDto(
                r.Id,
                r.Category.ToString(),
                r.Title,
                r.Message,
                r.ActionUrl,
                r.IsRead,
                r.CreatedAt))
            .ToList();

        return new PagedResult<NotificationDto>(items, page, pageSize, totalCount);
    }

    public Task<int> GetUnreadCountAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        context.Notifications
            .AsNoTracking()
            .CountAsync(
                n => n.TenantId == tenantId
                     && (n.UserId == null || n.UserId == userId)
                     && n.IsDeleted != true
                     && !n.IsRead,
                cancellationToken);

    public async Task<NotificationDto?> GetByIdAsync(
        Guid id, Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var row = await context.Notifications
            .AsNoTracking()
            .Where(n => n.Id == id
                        && n.TenantId == tenantId
                        && (n.UserId == null || n.UserId == userId)
                        && n.IsDeleted != true)
            .Select(n => new
            {
                n.Id,
                n.Category,
                n.Title,
                n.Message,
                n.ActionUrl,
                n.IsRead,
                n.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new NotificationDto(
                row.Id,
                row.Category.ToString(),
                row.Title,
                row.Message,
                row.ActionUrl,
                row.IsRead,
                row.CreatedAt);
    }

    public async Task<bool> MarkAsReadAsync(Guid id, Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var affected = await context.Notifications
            .Where(n => n.Id == id
                        && n.TenantId == tenantId
                        && (n.UserId == null || n.UserId == userId)
                        && n.IsDeleted != true
                        && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), cancellationToken);

        return affected > 0;
    }

    public Task MarkAllAsReadAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        context.Notifications
            .Where(n => n.TenantId == tenantId
                        && (n.UserId == null || n.UserId == userId)
                        && n.IsDeleted != true
                        && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), cancellationToken);

    public async Task AddAsync(Notification notification, CancellationToken cancellationToken) =>
        await context.Notifications.AddAsync(notification, cancellationToken);
}
