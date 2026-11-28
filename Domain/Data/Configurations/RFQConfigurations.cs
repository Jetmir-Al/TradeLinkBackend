using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.RFQ;

namespace TradeLinkBackend.Domain.Data.Configurations;

public class RfqItemConfiguration : IEntityTypeConfiguration<RfqItem>
{
    public void Configure(EntityTypeBuilder<RfqItem> builder)
    {
        builder.HasKey(ri => ri.Id);

        builder.Property(ri => ri.CatalogListPrice).HasPrecision(18, 4);
        builder.Property(ri => ri.TargetUnitPrice).HasPrecision(18, 4);
        builder.Property(ri => ri.QuotedUnitPrice).HasPrecision(18, 4);

        builder.HasOne(ri => ri.RfqRequest)
               .WithMany(r => r.Items)
               .HasForeignKey(ri => ri.RfqRequestId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ri => ri.Product)
               .WithMany()
               .HasForeignKey(ri => ri.ProductId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}



public class RfqRequestConfiguration : IEntityTypeConfiguration<RfqRequest>
{
    public void Configure(EntityTypeBuilder<RfqRequest> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.RfqNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(r => r.RfqNumber).IsUnique();

        builder.Property(r => r.TargetTotalAmount).HasPrecision(18, 2);
        builder.Property(r => r.QuotedTotalAmount).HasPrecision(18, 2);
        builder.Property(r => r.QuotedFreightAmount).HasPrecision(18, 2);

        builder.HasOne(r => r.BuyerTenant)
               .WithMany(t => t.SentRfqRequests)
               .HasForeignKey(r => r.BuyerTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.SupplierTenant)
               .WithMany(t => t.ReceivedRfqRequests)
               .HasForeignKey(r => r.SupplierTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.CreatedByUser)
               .WithMany()
               .HasForeignKey(r => r.CreatedByUserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ConvertedPurchaseOrder)
               .WithOne(po => po.SourceRfqRequest)
               .HasForeignKey<RfqRequest>(r => r.ConvertedPurchaseOrderId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

