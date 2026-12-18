using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Domain.Data.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ShipmentNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(s => s.ShipmentNumber).IsUnique();
        builder.Property(s => s.TotalWeightKg).HasPrecision(18, 2);

        builder.HasOne(s => s.PurchaseOrder)
               .WithMany(po => po.Shipments)
               .HasForeignKey(s => s.PurchaseOrderId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.BuyerTenant)
               .WithMany(t => t.IncomingShipments)
               .HasForeignKey(s => s.BuyerTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.SupplierTenant)
               .WithMany(t => t.OutgoingShipments)
               .HasForeignKey(s => s.SupplierTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.ReceivedByUser)
               .WithMany()
               .HasForeignKey(s => s.ReceivedByUserId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ShipmentItemConfiguration : IEntityTypeConfiguration<ShipmentItem>
{
    public void Configure(EntityTypeBuilder<ShipmentItem> builder)
    {
        builder.HasKey(si => si.Id);

        builder.HasOne(si => si.Shipment)
               .WithMany(s => s.Items)
               .HasForeignKey(si => si.ShipmentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(si => si.PurchaseOrderItem)
               .WithMany(poi => poi.ShipmentItems)
               .HasForeignKey(si => si.PurchaseOrderItemId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
