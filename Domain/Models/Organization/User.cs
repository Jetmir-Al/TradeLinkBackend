namespace TradeLinkBackend.Domain.Models.Organization;

public class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public decimal? ApprovalLimit { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<Role> Roles { get; set; } = new List<Role>();

    public User() { }
    
    private User(string fullName, string email, string passwordHash, decimal? approvalLimit, Guid tenantId, List<Role> roles)
    {
        FullName = fullName;
        Email = email;
        PasswordHash = passwordHash;
        ApprovalLimit = approvalLimit;
        TenantId = tenantId;
        CreatedAt = DateTimeOffset.UtcNow;
        Roles = roles;
    }

    private User(string fullName, decimal? approvalLimit, IReadOnlyList<Guid> roleIds)
    {
        FullName = fullName;
        ApprovalLimit = approvalLimit;
        Roles = roleIds.Select(id => new Role { Id = id }).ToList();
    }

    public static User Create(string fullName, string email, string passwordHash, decimal? approvalLimit, Guid tenantId, List<Role> roles)
        => new User(fullName, email, passwordHash, approvalLimit, tenantId, roles);

    public static User Update(string fullName, decimal? approvalLimit, IReadOnlyList<Guid> roleIds) 
        => new User(fullName, approvalLimit, roleIds);
}