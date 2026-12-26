using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Auth.Interfaces;
using TradeLinkBackend.Repositories.Auth.Repository;
using TradeLinkBackend.Repositories.Billing.Interfaces;
using TradeLinkBackend.Repositories.Billing.Repository;
using TradeLinkBackend.Repositories.Catalog.Interfaces;
using TradeLinkBackend.Repositories.Catalog.Repository;
using TradeLinkBackend.Repositories.Notifications.Intefaces;
using TradeLinkBackend.Repositories.Notifications.Repository;
using TradeLinkBackend.Repositories.Organization.Interfaces;
using TradeLinkBackend.Repositories.Organization.Repository;
using TradeLinkBackend.Repositories.Purchase.Interfaces;
using TradeLinkBackend.Repositories.Purchase.Repository;
using TradeLinkBackend.Repositories.RFQ.Interfaces;
using TradeLinkBackend.Repositories.RFQ.Repository;
using TradeLinkBackend.Repositories.Shipments.Interfaces;
using TradeLinkBackend.Repositories.Shipments.Repository;
using TradeLinkBackend.Repositories.Trading.Interfaces;
using TradeLinkBackend.Repositories.Trading.Repository;

namespace TradeLinkBackend.Infrastructure;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        RefreshTokens = new RefreshTokenRepository(_context);
        PasswordResetTokens = new PasswordResetTokenRepository(_context);
        Tenants = new TenantRepository(_context);
        Users = new UserRepository(_context);
        Roles = new RoleRepository(_context);
        Warehouses = new WarehouseRepository(_context);
        TradingPartnerships = new TradingPartnershipRepository(_context);
        Categories = new CategoryRepository(_context);
        Products = new ProductRepository(_context);
        PurchaseOrders = new PurchaseOrderRepository(_context);
        OrderApprovalLogs = new OrderApprovalLogRepository(_context);
        Shipments = new ShipmentRepository(_context);
        RfqRequests = new RfqRequestRepository(_context);
        Invoices = new InvoiceRepository(_context);
        Notifications = new NotificationRepository(_context);
    }

    public IRefreshTokenRepository RefreshTokens { get; }
    public IPasswordResetTokenRepository PasswordResetTokens { get; }
    public ITenantRepository Tenants { get; }
    public IUserRepository Users { get; }
    public IRoleRepository Roles { get; }
    public IWarehouseRepository Warehouses { get; }
    public ITradingPartnershipRepository TradingPartnerships { get; }
    public ICategoryRepository Categories { get; }
    public IProductRepository Products { get; }
    public IPurchaseOrderRepository PurchaseOrders { get; }
    public IOrderApprovalLogRepository OrderApprovalLogs { get; }
    public IShipmentRepository Shipments { get; }
    public IRfqRepository RfqRequests { get; }
    public IInvoiceRepository Invoices { get; }
    public INotificationRepository Notifications { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
        => _context.Dispose();
}
