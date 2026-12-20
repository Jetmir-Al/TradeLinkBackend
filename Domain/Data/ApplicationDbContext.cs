using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Models.Auth;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Domain.Models.Shipments;
using TradeLinkBackend.Domain.Models.Trading;
using TradeLinkBackend.Infrastructure.Interfaces;

namespace TradeLinkBackend.Domain.Data;

public class ApplicationDbContext : DbContext
{
    private readonly Guid? _currentTenantId;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {

    }
    private readonly ITenantContext? _tenantContext;
    private Guid? CurrentTenantId => _tenantContext?.TenantId;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantContext? tenantContext = null)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    // Authentication & Authorization
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    // Organization & Users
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
            .HasQueryFilter(w => !CurrentTenantId.HasValue || w.TenantId == CurrentTenantId);

        modelBuilder.Entity<Role>()
            .HasQueryFilter(r => !CurrentTenantId.HasValue || r.TenantId == null || r.TenantId == CurrentTenantId);

        modelBuilder.Entity<Notification>()
            .HasQueryFilter(n => !CurrentTenantId.HasValue || n.TenantId == CurrentTenantId);

        modelBuilder.Entity<TradingPartnership>()
            .HasQueryFilter(tp => !CurrentTenantId.HasValue
                || tp.BuyerTenantId == CurrentTenantId
                || tp.SupplierTenantId == CurrentTenantId);

        modelBuilder.Entity<PurchaseOrder>()
            .HasQueryFilter(po => !CurrentTenantId.HasValue
                || po.BuyerTenantId == CurrentTenantId
                || po.SupplierTenantId == CurrentTenantId);

        modelBuilder.Entity<Shipment>()
            .HasQueryFilter(s => !CurrentTenantId.HasValue
                || s.BuyerTenantId == CurrentTenantId
                || s.SupplierTenantId == CurrentTenantId);

        modelBuilder.Entity<RfqRequest>()
            .HasQueryFilter(r => !CurrentTenantId.HasValue
                || r.BuyerTenantId == CurrentTenantId
                || r.SupplierTenantId == CurrentTenantId);

        modelBuilder.Entity<Invoice>()
            .HasQueryFilter(i => !CurrentTenantId.HasValue
                || i.BuyerTenantId == CurrentTenantId
                || i.SupplierTenantId == CurrentTenantId);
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
