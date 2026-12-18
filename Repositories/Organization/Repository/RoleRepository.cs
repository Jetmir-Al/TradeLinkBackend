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
    public async Task<IReadOnlyList<Role>> GetAvailableRolesAsync(CancellationToken ct = default)
        => await db.Roles
            .AsNoTracking()
            .OrderBy(r => r.TenantId != null)
            .ThenBy(r => r.Name)
            .ToListAsync(ct);

    public Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Roles.FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<Role?> GetByNameAsync(string name, CancellationToken ct = default)
        => db.Roles.FirstOrDefaultAsync(r => r.Name == name, ct);

    public async Task AddAsync(Role role, CancellationToken ct = default)
        => await db.Roles.AddAsync(role, ct);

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
