using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeLinkBackend.Domain.Models.Catalog;

namespace TradeLinkBackend.Domain.Data.Configurations;

public class CategoryConfiguration: IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(120).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku).HasMaxLength(64).IsRequired();
        builder.Property(p => p.Name).HasMaxLength(250).IsRequired();
        builder.Property(p => p.Manufacturer).HasMaxLength(150);
        builder.Property(p => p.PackSizeLabel).HasMaxLength(100);
        builder.Property(p => p.BaseUnitPrice).HasPrecision(18, 4);

        // SKU is unique per supplier tenant
        builder.HasIndex(p => new { p.SupplierTenantId, p.Sku }).IsUnique();

        builder.HasOne(p => p.SupplierTenant)
               .WithMany()
               .HasForeignKey(p => p.SupplierTenantId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProductPriceTierConfiguration : IEntityTypeConfiguration<ProductPriceTier>
{
    public void Configure(EntityTypeBuilder<ProductPriceTier> builder)
    {
        builder.HasKey(pt => pt.Id);
        builder.Property(pt => pt.UnitPrice).HasPrecision(18, 4);

        builder.HasOne(pt => pt.Product)
               .WithMany(p => p.PriceTiers)
               .HasForeignKey(pt => pt.ProductId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}