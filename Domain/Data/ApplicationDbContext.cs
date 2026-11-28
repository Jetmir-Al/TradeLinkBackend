using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Domain.Models.Invoice;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Domain.Models.Shipments;
using TradeLinkBackend.Domain.Models.Trading;

namespace TradeLinkBackend.Domain.Data;

public class ApplicationDbContext : DbContext
{
    private readonly Guid? _currentTenantId;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {

    }
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    // Partners & Catalog
    public DbSet<TradingPartnership> TradingPartnerships => Set<TradingPartnership>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductPriceTier> ProductPriceTiers => Set<ProductPriceTier>();

    // Purchase Orders & Audit Logs
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<OrderApprovalLog> OrderApprovalLogs => Set<OrderApprovalLog>();

    // Shipments, RFQs & Billing
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentItem> ShipmentItems => Set<ShipmentItem>();
    public DbSet<RfqRequest> RfqRequests => Set<RfqRequest>();
    public DbSet<RfqItem> RfqItems => Set<RfqItem>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<Warehouse>()
            .HasQueryFilter(w => !_currentTenantId.HasValue || w.TenantId == _currentTenantId);

        modelBuilder.Entity<Role>()
            .HasQueryFilter(r => !_currentTenantId.HasValue || r.TenantId == null || r.TenantId == _currentTenantId);

        modelBuilder.Entity<Notification>()
            .HasQueryFilter(n => !_currentTenantId.HasValue || n.TenantId == _currentTenantId);

        modelBuilder.Entity<TradingPartnership>()
            .HasQueryFilter(tp => !_currentTenantId.HasValue
                || tp.BuyerTenantId == _currentTenantId
                || tp.SupplierTenantId == _currentTenantId);

        modelBuilder.Entity<PurchaseOrder>()
            .HasQueryFilter(po => !_currentTenantId.HasValue
                || po.BuyerTenantId == _currentTenantId
                || po.SupplierTenantId == _currentTenantId);

        modelBuilder.Entity<Shipment>()
            .HasQueryFilter(s => !_currentTenantId.HasValue
                || s.BuyerTenantId == _currentTenantId
                || s.SupplierTenantId == _currentTenantId);

        modelBuilder.Entity<RfqRequest>()
            .HasQueryFilter(r => !_currentTenantId.HasValue
                || r.BuyerTenantId == _currentTenantId
                || r.SupplierTenantId == _currentTenantId);

        modelBuilder.Entity<Invoice>()
            .HasQueryFilter(i => !_currentTenantId.HasValue
                || i.BuyerTenantId == _currentTenantId
                || i.SupplierTenantId == _currentTenantId);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Tenant>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
