using TradeLinkBackend.Repositories.Auth.Interfaces;
using TradeLinkBackend.Repositories.Billing.Interfaces;
using TradeLinkBackend.Repositories.Catalog.Interfaces;
using TradeLinkBackend.Repositories.Notifications.Intefaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;
using TradeLinkBackend.Repositories.Purchase.Interfaces;
using TradeLinkBackend.Repositories.RFQ.Interfaces;
using TradeLinkBackend.Repositories.Shipments.Interfaces;
using TradeLinkBackend.Repositories.Trading.Interfaces;

namespace TradeLinkBackend.Infrastructure.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRefreshTokenRepository RefreshTokens { get; }
    IPasswordResetTokenRepository PasswordResetTokens { get; }
    ITenantRepository Tenants { get; }
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    IWarehouseRepository Warehouses { get; }
    ITradingPartnershipRepository TradingPartnerships { get; }
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    IPurchaseOrderRepository PurchaseOrders { get; }
    IOrderApprovalLogRepository OrderApprovalLogs { get; }
    IShipmentRepository Shipments { get; }
    IRfqRepository RfqRequests { get; }
    IInvoiceRepository Invoices { get; }
    INotificationRepository Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
