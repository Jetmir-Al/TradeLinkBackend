using Microsoft.EntityFrameworkCore;
using System.Data;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class RoleRepository(ApplicationDbContext db) : IRoleRepository
{
    public async Task<IReadOnlyList<Role>> GetAvailableRolesAsync(Guid tenantId, CancellationToken cancellationToken)
        => await db.Roles
            .AsNoTracking()
            .OrderBy(r => r.TenantId != null || r.TenantId == tenantId)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

    public Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.Roles.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken)
        => db.Roles.FirstOrDefaultAsync(r => r.Name == name, cancellationToken);

    public async Task AddAsync(Role role, CancellationToken cancellationToken)
        => await db.Roles.AddAsync(role, cancellationToken);

    public async Task RemoveAsync(Guid roleId, CancellationToken cancellationToken) => 
        await db.Roles
            .Where(data => data.Id == roleId)
            .ExecuteDeleteAsync(cancellationToken);

    public async Task UpdateRoleAsync(Guid roleId, UpdateRoleRequestDto requestDto, CancellationToken cancellationToken)
       => await db.Roles
            .Where(data => data.Id == roleId)
            .ExecuteUpdateAsync(data => 
                data.SetProperty(d => d.Name, requestDto.Name)
                     .SetProperty(d => d.Description, requestDto.Description),
            cancellationToken);

}
