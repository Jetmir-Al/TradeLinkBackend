using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Domain.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<OrderApprovalLog>
{
    public void Configure(EntityTypeBuilder<OrderApprovalLog> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Comment).HasMaxLength(500);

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
