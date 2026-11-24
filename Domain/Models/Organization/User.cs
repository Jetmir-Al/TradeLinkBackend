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
}


