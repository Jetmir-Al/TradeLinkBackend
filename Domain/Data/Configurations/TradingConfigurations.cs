using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Trading;

namespace TradeLinkBackend.Domain.Data.Configurations;

public class TradingPartnershipConfiguration: IEntityTypeConfiguration<TradingPartnership>
{
    public void Configure(EntityTypeBuilder<TradingPartnership> builder)
    {
        builder.HasKey(tp => tp.Id);

        builder.Property(tp => tp.OnTimeSlaRate).HasPrecision(5, 2);

        // Prevent duplicate buyer-supplier pairs
        builder.HasIndex(tp => new { tp.BuyerTenantId, tp.SupplierTenantId }).IsUnique();

        builder.HasOne(tp => tp.BuyerTenant)
               .WithMany()
               .HasForeignKey(tp => tp.BuyerTenantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(tp => tp.SupplierTenant)
               .WithMany()
               .HasForeignKey(tp => tp.SupplierTenantId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
