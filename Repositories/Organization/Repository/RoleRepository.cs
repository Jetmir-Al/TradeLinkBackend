using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class RoleRepository(ApplicationDbContext context) : IRoleRepository
{
    public async Task<IReadOnlyList<RoleDto>> GetAvailableRolesAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.Roles
            .AsNoTracking()
            .Where(r => r.TenantId == null || r.TenantId == tenantId)
            .OrderBy(r => r.TenantId != null)
            .ThenBy(r => r.Name)
            .Select(r => new RoleDto(r.Id, r.Name, r.Description, r.TenantId == null, r.Permissions))
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, Guid tenantId, Guid? excludeRoleId, CancellationToken cancellationToken)
    {
        var query = context.Roles
            .Where(r => r.Name == name && (r.TenantId == null || r.TenantId == tenantId));

        if (excludeRoleId is { } roleId)
            query = query.Where(r => r.Id != roleId);

        return query.AnyAsync(cancellationToken);
    }

    public Task<Role?> GetForUpdateAsync(Guid roleId, Guid tenantId, CancellationToken cancellationToken) =>
        context.Roles.FirstOrDefaultAsync(
            r => r.Id == roleId && (r.TenantId == null || r.TenantId == tenantId),
            cancellationToken);

    public async Task<IReadOnlyList<Role>> GetByIdsAsync(IReadOnlyCollection<Guid> roleIds, Guid tenantId, CancellationToken cancellationToken)
    {
        if (roleIds.Count == 0)
            return [];

        return await context.Roles
            .Where(r => roleIds.Contains(r.Id) && (r.TenantId == null || r.TenantId == tenantId))
            .ToListAsync(cancellationToken);
    }

    public Task<Role?> GetSystemRoleByNameAsync(string name, CancellationToken cancellationToken) =>
        context.Roles.FirstOrDefaultAsync(r => r.TenantId == null && r.Name == name, cancellationToken);

    public async Task AddAsync(Role role, CancellationToken cancellationToken) =>
        await context.Roles.AddAsync(role, cancellationToken);

    public Task UpdateAsync(Role role, CancellationToken cancellationToken)
    {
        // execute update async
        if (context.Entry(role).State == EntityState.Detached)
            context.Roles.Update(role);

        return Task.CompletedTask;
    }

    public async Task<bool> RemoveAsync(Guid roleId, Guid tenantId, CancellationToken cancellationToken)
    {
        var affected = await context.Roles
            .Where(r => r.Id == roleId && r.TenantId == tenantId)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }
}
