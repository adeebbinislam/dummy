using Microsoft.EntityFrameworkCore;
using PricingEngine.Domain.Entities;

namespace PricingEngine.Infrastructure.Persistence;

public class PricingDbContext : DbContext
{
    public PricingDbContext(DbContextOptions<PricingDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductInventory> ProductInventories => Set<ProductInventory>();
    public DbSet<ProductTierPricing> ProductTierPricings => Set<ProductTierPricing>();
    public DbSet<CustomerGroup> CustomerGroups => Set<CustomerGroup>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerGroupPricing> CustomerGroupPricings => Set<CustomerGroupPricing>();
    public DbSet<CustomerContractPricing> CustomerContractPricings => Set<CustomerContractPricing>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureProduct(modelBuilder);
        ConfigureProductInventory(modelBuilder);
        ConfigureProductTierPricing(modelBuilder);
        ConfigureCustomerGroup(modelBuilder);
        ConfigureCustomer(modelBuilder);
        ConfigureCustomerGroupPricing(modelBuilder);
        ConfigureCustomerContractPricing(modelBuilder);
        ConfigureCartItem(modelBuilder);
    }

    private void ConfigureProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.HasIndex(e => e.SKU)
                .IsUnique()
                .HasDatabaseName("IX_Product_SKU");

            entity.HasIndex(e => e.IsActive)
                .HasDatabaseName("IX_Product_IsActive")
                .HasFilter("\"IsActive\" = true");

            entity.Property(e => e.SKU)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.BasePrice)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.HasCheckConstraint("CK_Product_BasePrice", "\"BasePrice\" >= 0");
        });
    }

    private void ConfigureProductInventory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductInventory>(entity =>
        {
            entity.HasKey(e => e.ProductInventoryId);

            entity.HasIndex(e => e.ProductId)
                .IsUnique()
                .HasDatabaseName("IX_ProductInventory_ProductId");

            entity.Property(e => e.QuantityOnHand)
                .IsRequired();

            entity.Property(e => e.LastUpdated)
                .IsRequired();

            entity.HasOne(e => e.Product)
                .WithOne()
                .HasForeignKey<ProductInventory>(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasCheckConstraint("CK_ProductInventory_QuantityOnHand", "\"QuantityOnHand\" >= 0");
        });
    }

    private void ConfigureProductTierPricing(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductTierPricing>(entity =>
        {
            entity.HasKey(e => e.ProductTierPricingId);

            entity.HasIndex(e => new { e.ProductId, e.MinQuantity })
                .HasDatabaseName("IX_ProductTierPricing_Lookup")
                .HasFilter("\"IsActive\" = true");

            entity.HasIndex(e => new { e.ProductId, e.MinQuantity, e.MaxQuantity })
                .IsUnique()
                .HasDatabaseName("IX_ProductTierPricing_Unique")
                .HasFilter("\"IsActive\" = true");

            entity.Property(e => e.MinQuantity)
                .IsRequired();

            entity.Property(e => e.UnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasCheckConstraint("CK_ProductTierPricing_MinQuantity", "\"MinQuantity\" > 0");
            entity.HasCheckConstraint("CK_ProductTierPricing_MaxQuantity", "\"MaxQuantity\" IS NULL OR \"MaxQuantity\" > \"MinQuantity\"");
            entity.HasCheckConstraint("CK_ProductTierPricing_UnitPrice", "\"UnitPrice\" >= 0");
        });
    }

    private void ConfigureCustomerGroup(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerGroup>(entity =>
        {
            entity.HasKey(e => e.CustomerGroupId);

            entity.HasIndex(e => e.GroupName)
                .IsUnique()
                .HasDatabaseName("IX_CustomerGroup_GroupName");

            entity.Property(e => e.GroupName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Description)
                .HasMaxLength(500);
        });
    }

    private void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId);

            entity.HasIndex(e => e.CustomerCode)
                .IsUnique()
                .HasDatabaseName("IX_Customer_CustomerCode");

            entity.HasIndex(e => e.CustomerGroupId)
                .HasDatabaseName("IX_Customer_CustomerGroupId")
                .HasFilter("\"CustomerGroupId\" IS NOT NULL");

            entity.Property(e => e.CustomerCode)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.CompanyName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Phone)
                .HasMaxLength(20);

            entity.HasOne(e => e.CustomerGroup)
                .WithMany(cg => cg.Customers)
                .HasForeignKey(e => e.CustomerGroupId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureCustomerGroupPricing(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerGroupPricing>(entity =>
        {
            entity.HasKey(e => e.CustomerGroupPricingId);

            entity.HasIndex(e => new { e.CustomerGroupId, e.ProductId, e.MinQuantity })
                .HasDatabaseName("IX_CustomerGroupPricing_Lookup")
                .HasFilter("\"IsActive\" = true");

            entity.HasIndex(e => new { e.CustomerGroupId, e.ProductId, e.MinQuantity, e.MaxQuantity })
                .IsUnique()
                .HasDatabaseName("IX_CustomerGroupPricing_Unique")
                .HasFilter("\"IsActive\" = true");

            entity.Property(e => e.MinQuantity)
                .IsRequired();

            entity.Property(e => e.UnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.HasOne(e => e.CustomerGroup)
                .WithMany()
                .HasForeignKey(e => e.CustomerGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasCheckConstraint("CK_CustomerGroupPricing_MinQuantity", "\"MinQuantity\" > 0");
            entity.HasCheckConstraint("CK_CustomerGroupPricing_MaxQuantity", "\"MaxQuantity\" IS NULL OR \"MaxQuantity\" > \"MinQuantity\"");
            entity.HasCheckConstraint("CK_CustomerGroupPricing_UnitPrice", "\"UnitPrice\" >= 0");
        });
    }

    private void ConfigureCustomerContractPricing(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerContractPricing>(entity =>
        {
            entity.HasKey(e => e.CustomerContractPricingId);

            entity.HasIndex(e => new { e.CustomerId, e.ProductId, e.EffectiveFrom, e.EffectiveTo })
                .HasDatabaseName("IX_CustomerContractPricing_Lookup")
                .HasFilter("\"IsActive\" = true");

            entity.HasIndex(e => e.ContractNumber)
                .HasDatabaseName("IX_CustomerContractPricing_ContractNumber");

            entity.HasIndex(e => new { e.CustomerId, e.ProductId, e.EffectiveFrom, e.EffectiveTo })
                .IsUnique()
                .HasDatabaseName("IX_CustomerContractPricing_Unique")
                .HasFilter("\"IsActive\" = true");

            entity.Property(e => e.ContractNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.UnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.Property(e => e.EffectiveFrom)
                .IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasCheckConstraint("CK_CustomerContractPricing_UnitPrice", "\"UnitPrice\" >= 0");
            entity.HasCheckConstraint("CK_CustomerContractPricing_EffectiveTo", "\"EffectiveTo\" IS NULL OR \"EffectiveTo\" > \"EffectiveFrom\"");
            entity.HasCheckConstraint("CK_CustomerContractPricing_MaxQuantity", "\"MaxQuantity\" IS NULL OR \"MinQuantity\" IS NULL OR \"MaxQuantity\" > \"MinQuantity\"");
        });
    }

    private void ConfigureCartItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.CartItemId);

            entity.HasIndex(e => e.CustomerId)
                .HasDatabaseName("IX_CartItem_Customer");

            entity.HasIndex(e => new { e.CustomerId, e.ProductId })
                .HasDatabaseName("IX_CartItem_CustomerProduct");

            entity.Property(e => e.Quantity)
                .IsRequired();

            entity.Property(e => e.ResolvedUnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.Property(e => e.LineTotal)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.Property(e => e.PriceSource)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.AddedAt)
                .IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasCheckConstraint("CK_CartItem_Quantity", "\"Quantity\" > 0");
            entity.HasCheckConstraint("CK_CartItem_ResolvedUnitPrice", "\"ResolvedUnitPrice\" >= 0");
        });
    }
}
