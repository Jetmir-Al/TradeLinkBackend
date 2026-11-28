using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Domain.Data.Configurations;

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.HasKey(po => po.Id);

        builder.Property(po => po.PoNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(po => po.PoNumber).IsUnique();

        builder.Property(po => po.SubtotalAmount).HasPrecision(18, 2);
        builder.Property(po => po.DiscountAmount).HasPrecision(18, 2);
        builder.Property(po => po.FreightAmount).HasPrecision(18, 2);
        builder.Property(po => po.TaxAmount).HasPrecision(18, 2);
        builder.Property(po => po.GrandTotal).HasPrecision(18, 2);

        builder.HasOne(po => po.BuyerTenant)
               .WithMany()
               .HasForeignKey(po => po.BuyerTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(po => po.SupplierTenant)
               .WithMany()
               .HasForeignKey(po => po.SupplierTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(po => po.CreatedByUser)
               .WithMany()
               .HasForeignKey(po => po.CreatedByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.SkuSnapshot).HasMaxLength(64).IsRequired();
        builder.Property(i => i.ProductNameSnapshot).HasMaxLength(250).IsRequired();
        builder.Property(i => i.AppliedUnitPrice).HasPrecision(18, 4);
        builder.Property(i => i.LineTotal).HasPrecision(18, 2);

        builder.HasOne(i => i.PurchaseOrder)
               .WithMany(po => po.Items)
               .HasForeignKey(i => i.PurchaseOrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
               .WithMany()
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderApprovalLogConfiguration : IEntityTypeConfiguration<OrderApprovalLog>
{
    public void Configure(EntityTypeBuilder<OrderApprovalLog> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasOne(l => l.PurchaseOrder)
               .WithMany(po => po.ApprovalLogs)
               .HasForeignKey(l => l.PurchaseOrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.ActionByUser)
               .WithMany()
               .HasForeignKey(l => l.ActionByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}