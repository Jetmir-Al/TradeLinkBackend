using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Billing;

namespace TradeLinkBackend.Domain.Data.Configurations;


public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(inv => inv.Id);

        builder.Property(inv => inv.InvoiceNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(inv => inv.InvoiceNumber).IsUnique();

        builder.Property(inv => inv.TotalAmount).HasPrecision(18, 2);
        builder.Property(inv => inv.AmountPaid).HasPrecision(18, 2);

        builder.HasOne(inv => inv.PurchaseOrder)
               .WithMany()
               .HasForeignKey(inv => inv.PurchaseOrderId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(inv => inv.BuyerTenant)
               .WithMany()
               .HasForeignKey(inv => inv.BuyerTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(inv => inv.SupplierTenant)
               .WithMany()
               .HasForeignKey(inv => inv.SupplierTenantId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

