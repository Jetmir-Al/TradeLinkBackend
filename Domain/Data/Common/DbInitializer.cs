using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Domain.Models.Shipments;
using TradeLinkBackend.Domain.Models.Trading;

namespace TradeLinkBackend.Domain.Data.Common;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Tenants.IgnoreQueryFilters().AnyAsync())
            return;

        var hasher = new PasswordHasher<User>();
        var now = DateTimeOffset.UtcNow;

        // 1. Global Default Roles
        var adminRole = new Role { Id = Guid.NewGuid(), Name = "Admin", Description = "Full organization & billing control", CreatedAt = now };
        var buyerRole = new Role { Id = Guid.NewGuid(), Name = "Buyer", Description = "Create orders, RFQs, and manage catalog carts", CreatedAt = now };
        var approverRole = new Role { Id = Guid.NewGuid(), Name = "Approver", Description = "Approve purchase orders within spending limit", CreatedAt = now };
        var warehouseRole = new Role { Id = Guid.NewGuid(), Name = "Warehouse", Description = "Receive shipments and sign off PODs", CreatedAt = now };

        await db.Roles.AddRangeAsync(adminRole, buyerRole, approverRole, warehouseRole);

        // 2. Tenants (1 Buyer, 1 Supplier)
        var buyerTenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Apex Manufacturing Corp",
            Description = "Precision CNC aerospace and automotive component manufacturer.",
            ContactEmail = "procurement@apexmfg.com",
            ContactPhone = "+1 (312) 555-0148",
            Address = "1420 Industrial Pkwy",
            City = "Chicago",
            Country = "USA",
            PostalCode = "60632",
            TaxVatId = "US-36-4892014",
            AccountType = AccountType.Buyer,
            IsActive = true,
            IsVerified = true,
            CreditLimit = 250000m,
            AvailableCredit = 218500m,
            DefaultCurrency = "USD",
            CreatedAt = now.AddMonths(-6)
        };

        var supplierTenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Vanguard Industrial Supply",
            Description = "Wholesale distributor of bearings, pneumatics, MRO fasteners, and safety equipment.",
            ContactEmail = "orders@vanguardindustrial.com",
            ContactPhone = "+1 (412) 555-0192",
            Address = "880 Steel Valley Blvd",
            City = "Pittsburgh",
            Country = "USA",
            PostalCode = "15222",
            TaxVatId = "US-25-7741902",
            AccountType = AccountType.Supplier,
            IsActive = true,
            IsVerified = true,
            DefaultCurrency = "USD",
            CreatedAt = now.AddYears(-1)
        };

        await db.Tenants.AddRangeAsync(buyerTenant, supplierTenant);

        // 3. Users
        var sarah = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Sarah Chen",
            Email = "sarah.chen@apexmfg.com",
            ApprovalLimit = 25000m,
            TenantId = buyerTenant.Id,
            CreatedAt = now.AddMonths(-6),
            Roles = new List<Role> { adminRole, approverRole }
        };
        sarah.PasswordHash = hasher.HashPassword(sarah, "TradeLink123!");

        var david = new User
        {
            Id = Guid.NewGuid(),
            FullName = "David Kim",
            Email = "david.kim@apexmfg.com",
            ApprovalLimit = 2500m,
            TenantId = buyerTenant.Id,
            CreatedAt = now.AddMonths(-3),
            Roles = new List<Role> { buyerRole }
        };
        david.PasswordHash = hasher.HashPassword(david, "TradeLink123!");

        var marcus = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Marcus Vance",
            Email = "marcus.vance@vanguardindustrial.com",
            ApprovalLimit = null,
            TenantId = supplierTenant.Id,
            CreatedAt = now.AddYears(-1),
            Roles = new List<Role> { adminRole }
        };
        marcus.PasswordHash = hasher.HashPassword(marcus, "TradeLink123!");

        await db.Users.AddRangeAsync(sarah, david, marcus);

        // 4. Warehouses
        var buyerWarehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            TenantId = buyerTenant.Id,
            Name = "Chicago Main Receiving Hub (Dock B)",
            Address = "1420 Industrial Pkwy, Bay 4",
            City = "Chicago",
            Country = "USA",
            PostalCode = "60632",
            IsDefault = true,
            CreatedAt = now.AddMonths(-6)
        };

        var supplierWarehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            TenantId = supplierTenant.Id,
            Name = "Pittsburgh Central Fulfillment Center",
            Address = "880 Steel Valley Blvd",
            City = "Pittsburgh",
            Country = "USA",
            PostalCode = "15222",
            IsDefault = true,
            CreatedAt = now.AddYears(-1)
        };

        await db.Warehouses.AddRangeAsync(buyerWarehouse, supplierWarehouse);

        // 5. Trading Partnership
        var partnership = new TradingPartnership
        {
            Id = Guid.NewGuid(),
            BuyerTenantId = buyerTenant.Id,
            SupplierTenantId = supplierTenant.Id,
            Status = PartnershipStatus.Verified,
            PaymentTerms = PaymentTerms.Net30,
            OnTimeSlaRate = 98.4m,
            CreatedAt = now.AddMonths(-5)
        };
        await db.TradingPartnerships.AddAsync(partnership);

        // 6. Categories & Products with Volume Price Tiers
        var catBearings = new Category { Id = Guid.NewGuid(), Name = "Bearings & Power Transmission", Slug = "bearings-power-transmission" };
        var catFasteners = new Category { Id = Guid.NewGuid(), Name = "Industrial Fasteners", Slug = "industrial-fasteners" };
        var catPneumatics = new Category { Id = Guid.NewGuid(), Name = "Pneumatics & Hydraulics", Slug = "pneumatics-hydraulics" };
        await db.Categories.AddRangeAsync(catBearings, catFasteners, catPneumatics);

        var prodBearing = new Product
        {
            Id = Guid.NewGuid(),
            SupplierTenantId = supplierTenant.Id,
            CategoryId = catBearings.Id,
            Sku = "SKF-6205-2RS1",
            Name = "Deep Groove Ball Bearing 25x52x15mm Sealed",
            Manufacturer = "SKF",
            PackSizeLabel = "Box of 10",
            BaseUnitPrice = 42.50m,
            StockQuantity = 480,
            LowStockThreshold = 50,
            TechnicalSpecsJson = """{"BoreDiameter":"25 mm","OuterDiameter":"52 mm","Width":"15 mm","SealType":"Double Rubber (2RS1)","DynamicLoadRating":"14.8 kN"}""",
            PriceTiers = new List<ProductPriceTier>
            {
                new() { Id = Guid.NewGuid(), MinQuantity = 1, MaxQuantity = 9, UnitPrice = 42.50m },
                new() { Id = Guid.NewGuid(), MinQuantity = 10, MaxQuantity = 49, UnitPrice = 38.00m },
                new() { Id = Guid.NewGuid(), MinQuantity = 50, MaxQuantity = null, UnitPrice = 34.25m }
            }
        };

        var prodBolt = new Product
        {
            Id = Guid.NewGuid(),
            SupplierTenantId = supplierTenant.Id,
            CategoryId = catFasteners.Id,
            Sku = "FST-M12-88-ZP",
            Name = "M12x40mm Grade 8.8 Hex Cap Screw Zinc Plated",
            Manufacturer = "Brighton-Best",
            PackSizeLabel = "Carton of 250",
            BaseUnitPrice = 68.00m,
            StockQuantity = 32, // Triggers Low-Stock Alert
            LowStockThreshold = 40,
            TechnicalSpecsJson = """{"ThreadSize":"M12-1.75","Length":"40 mm","Grade":"ISO 8.8","Finish":"Zinc Plated"}""",
            PriceTiers = new List<ProductPriceTier>
            {
                new() { Id = Guid.NewGuid(), MinQuantity = 1, MaxQuantity = 4, UnitPrice = 68.00m },
                new() { Id = Guid.NewGuid(), MinQuantity = 5, MaxQuantity = 19, UnitPrice = 61.50m },
                new() { Id = Guid.NewGuid(), MinQuantity = 20, MaxQuantity = null, UnitPrice = 55.00m }
            }
        };

        var prodValve = new Product
        {
            Id = Guid.NewGuid(),
            SupplierTenantId = supplierTenant.Id,
            CategoryId = catPneumatics.Id,
            Sku = "SMC-SY5120-5LZD",
            Name = "5-Port Solenoid Valve 24VDC DIN Connector",
            Manufacturer = "SMC",
            PackSizeLabel = "Single Unit",
            BaseUnitPrice = 89.00m,
            StockQuantity = 145,
            LowStockThreshold = 20,
            TechnicalSpecsJson = """{"Voltage":"24V DC","PortSize":"1/4 PT","MaxOperatingPressure":"0.7 MPa","ResponseTime":"15 ms"}""",
            PriceTiers = new List<ProductPriceTier>
            {
                new() { Id = Guid.NewGuid(), MinQuantity = 1, MaxQuantity = 9, UnitPrice = 89.00m },
                new() { Id = Guid.NewGuid(), MinQuantity = 10, MaxQuantity = null, UnitPrice = 79.50m }
            }
        };

        await db.Products.AddRangeAsync(prodBearing, prodBolt, prodValve);

        // 7. Sample Purchase Orders (1 InTransit + 1 PendingApproval)
        var activePo = new PurchaseOrder
        {
            Id = Guid.NewGuid(),
            PoNumber = "PO-2026-8901",
            PoReference = "LINE-A-MAINT-Q4",
            BuyerTenantId = buyerTenant.Id,
            SupplierTenantId = supplierTenant.Id,
            CreatedByUserId = sarah.Id,
            Status = PurchaseOrderStatus.InTransit,
            PaymentTerms = PaymentTerms.Net30,
            SubtotalAmount = 1520.00m,
            FreightAmount = 65.00m,
            TaxAmount = 0m,
            GrandTotal = 1585.00m,
            ExpectedDeliveryDate = now.AddDays(1),
            CreatedAt = now.AddDays(-3),
            Items = new List<PurchaseOrderItem>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ProductId = prodBearing.Id,
                    SkuSnapshot = prodBearing.Sku,
                    ProductNameSnapshot = prodBearing.Name,
                    Quantity = 40,
                    AppliedUnitPrice = 38.00m,
                    LineTotal = 1520.00m
                }
            },
            ApprovalLogs = new List<OrderApprovalLog>
            {
                new() { Id = Guid.NewGuid(), ActionByUserId = sarah.Id, Action = ApprovalAction.Submitted, Comment = "Urgent Q4 spindle overhaul", CreatedAt = now.AddDays(-3) },
                new() { Id = Guid.NewGuid(), ActionByUserId = sarah.Id, Action = ApprovalAction.Approved, Comment = "Auto-approved within limit", CreatedAt = now.AddDays(-3) }
            }
        };

        var pendingPo = new PurchaseOrder
        {
            Id = Guid.NewGuid(),
            PoNumber = "PO-2026-8902",
            PoReference = "CELL-4-PNEUMATICS",
            BuyerTenantId = buyerTenant.Id,
            SupplierTenantId = supplierTenant.Id,
            CreatedByUserId = david.Id,
            Status = PurchaseOrderStatus.PendingApproval,
            PaymentTerms = PaymentTerms.Net30,
            SubtotalAmount = 3975.00m,
            FreightAmount = 95.00m,
            TaxAmount = 0m,
            GrandTotal = 4070.00m, // Exceeds David's $2,500 limit -> routed to Sarah
            ExpectedDeliveryDate = now.AddDays(5),
            CreatedAt = now.AddHours(-4),
            Items = new List<PurchaseOrderItem>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ProductId = prodValve.Id,
                    SkuSnapshot = prodValve.Sku,
                    ProductNameSnapshot = prodValve.Name,
                    Quantity = 50,
                    AppliedUnitPrice = 79.50m,
                    LineTotal = 3975.00m
                }
            },
            ApprovalLogs = new List<OrderApprovalLog>
            {
                new() { Id = Guid.NewGuid(), ActionByUserId = david.Id, Action = ApprovalAction.Submitted, Comment = "Exceeds $2,500 buyer limit — requires manager sign-off", CreatedAt = now.AddHours(-4) }
            }
        };

        await db.PurchaseOrders.AddRangeAsync(activePo, pendingPo);

        // 8. Shipment, Invoice, RFQ & Notification
        var shipment = new Shipment
        {
            Id = Guid.NewGuid(),
            ShipmentNumber = "SHP-2026-3001",
            PurchaseOrderId = activePo.Id,
            BuyerTenantId = buyerTenant.Id,
            SupplierTenantId = supplierTenant.Id,
            CarrierName = "FedEx Freight Priority",
            TrackingNumber = "FXF-8841209471",
            Status = ShipmentStatus.InTransit,
            TotalWeightKg = 84.5m,
            CreatedAt = now.AddDays(-2),
            Items = new List<ShipmentItem>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderItemId = activePo.Items.First().Id,
                    QuantityShipped = 40
                }
            }
        };
        await db.Shipments.AddAsync(shipment);

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = "INV-2026-4101",
            PurchaseOrderId = activePo.Id,
            BuyerTenantId = buyerTenant.Id,
            SupplierTenantId = supplierTenant.Id,
            Status = InvoiceStatus.Open,
            TotalAmount = 1585.00m,
            AmountPaid = 0m,
            DueDate = now.AddDays(28)
        };
        await db.Invoices.AddAsync(invoice);

        var rfq = new RfqRequest
        {
            Id = Guid.NewGuid(),
            RfqNumber = "RFQ-2026-1001",
            Subject = "2027 Annual Blanket Contract — SKF Bearings & Fasteners",
            BuyerTenantId = buyerTenant.Id,
            SupplierTenantId = supplierTenant.Id,
            CreatedByUserId = sarah.Id,
            Status = RfqStatus.QuoteReceived,
            TargetTotalAmount = 16000.00m,
            QuotedTotalAmount = 16450.00m,
            QuotedFreightAmount = 0m,
            CreatedAt = now.AddDays(-5),
            Items = new List<RfqItem>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ProductId = prodBearing.Id,
                    RequestedQuantity = 500,
                    CatalogListPrice = 34.25m,
                    TargetUnitPrice = 32.00m,
                    QuotedUnitPrice = 32.90m
                }
            }
        };
        await db.RfqRequests.AddAsync(rfq);

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            TenantId = buyerTenant.Id,
            UserId = sarah.Id,
            Category = NotificationCategory.OrderAndApproval,
            Title = "Approval Required: PO-2026-8902 ($4,070.00)",
            Message = "David Kim submitted PO-2026-8902 for 50x SMC Solenoid Valves, exceeding his $2,500 approval limit.",
            ActionUrl = "/orders?po=PO-2026-8902",
            IsRead = false,
            CreatedAt = now.AddHours(-4)
        };
        await db.Notifications.AddAsync(notification);

        await db.SaveChangesAsync();
    }
}
