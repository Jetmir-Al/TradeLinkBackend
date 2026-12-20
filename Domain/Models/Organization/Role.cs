namespace TradeLinkBackend.Domain.Models.Organization;

public class Role
{
    public Guid Id { get; set; }
    public Guid? TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<string> Permissions { get; set; } = [];
    public ICollection<User> Users { get; set; } = new List<User>();
}
