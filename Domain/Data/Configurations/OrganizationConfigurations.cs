using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Domain.Data.Configurations.Organization;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.Property(t => t.TaxVatId).HasMaxLength(64).IsRequired();
        builder.HasIndex(t => t.TaxVatId).IsUnique();

        builder.Property(t => t.CreditLimit).HasPrecision(18, 2);
        builder.Property(t => t.AvailableCredit).HasPrecision(18, 2);
        builder.Property(t => t.DefaultCurrency).HasMaxLength(3).IsRequired();
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.FullName).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(200).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.ApprovalLimit).HasPrecision(18, 2);

        builder.HasOne(u => u.Tenant)
               .WithMany(t => t.Users)
               .HasForeignKey(u => u.TenantId)
               .OnDelete(DeleteBehavior.Cascade);

        // Explicit join table name for Many-to-Many User <-> Role
        builder.HasMany(u => u.Roles)
               .WithMany(r => r.Users)
               .UsingEntity(j => j.ToTable("UserRoles"));
    }
}

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(500);

        // Prevents duplicate role names within the same tenant
        builder.HasIndex(r => new { r.TenantId, r.Name }).IsUnique();

        builder.Property(r => r.Permissions)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb");


        builder.HasOne(r => r.Tenant)
               .WithMany(t => t.Roles)
               .HasForeignKey(r => r.TenantId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name).HasMaxLength(150).IsRequired();
        builder.Property(w => w.Address).HasMaxLength(300).IsRequired();
        builder.Property(w => w.City).HasMaxLength(100).IsRequired();
        builder.Property(w => w.Country).HasMaxLength(100).IsRequired();
        builder.Property(w => w.PostalCode).HasMaxLength(30).IsRequired();

        builder.HasOne(w => w.Tenant)
               .WithMany(t => t.Warehouses)
               .HasForeignKey(w => w.TenantId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}


public static class TradeLinkPermissions
{
    public const string OrdersView = "orders.view";
    public const string OrdersCreate = "orders.create";
    public const string OrdersApprove = "orders.approve";
    public const string OrdersCancelDispute = "orders.cancel_dispute";
    public const string CatalogManage = "catalog.manage";
    public const string ShipmentsManage = "shipments.manage";
    public const string BillingView = "billing.view";
    public const string BillingPayVoid = "billing.pay_void";
    public const string PartnersManage = "partners.manage";
    public const string OrgManage = "org.manage";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        OrdersView, OrdersCreate, OrdersApprove, OrdersCancelDispute,
        CatalogManage, ShipmentsManage, BillingView, BillingPayVoid,
        PartnersManage, OrgManage
    };
}
