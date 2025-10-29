    using E_Commerce_Marketplace.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Marketplace.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ShopOrder> ShopOrders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            // Shop unique constraints
            modelBuilder.Entity<Shop>()
                .HasIndex(s => s.OwnerId)
                .IsUnique();

            modelBuilder.Entity<Shop>()
                .HasIndex(s => s.ShopName)
                .IsUnique();

            // ProductVariant unique constraint
            modelBuilder.Entity<ProductVariant>()
                .HasIndex(pv => pv.Sku)
                .IsUnique();

            // Order_Items - order_id should not be unique (one order can have many items)
            // Remove the unique constraint from the SQL as it's incorrect

            // Configure decimal precision
            modelBuilder.Entity<Shop>()
                .Property(s => s.ShopRating)
                .HasPrecision(3, 2);

            modelBuilder.Entity<ProductVariant>()
                .Property(pv => pv.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.PriceAtPurchase)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(10, 2);

            // ===== User ↔ Address =====
            modelBuilder.Entity<User>()
                .HasMany(u => u.Addresses)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== User ↔ Shop =====
            modelBuilder.Entity<User>()
                .HasOne(u => u.Shop)
                .WithOne(s => s.Owner)
                .HasForeignKey<Shop>(s => s.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== Product ↔ Category, Shop =====
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Shop)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.ShopId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== ProductVariant ↔ Product =====
            modelBuilder.Entity<ProductVariant>()
                .HasOne(pv => pv.Product)
                .WithMany(p => p.Variants)
                .HasForeignKey(pv => pv.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== Order ↔ User, Address =====
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.ShippingAddress)
                .WithMany()
                .HasForeignKey(o => o.ShipingAddressId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== ShopOrder ↔ Order, Shop =====
            modelBuilder.Entity<ShopOrder>()
                .HasOne(so => so.Order)
                .WithMany(o => o.ShopOrders)
                .HasForeignKey(so => so.OrderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ShopOrder>()
                .HasOne(so => so.Shop)
                .WithMany(s => s.ShopOrders)
                .HasForeignKey(so => so.ShopId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== ShopOrder ↔ OrderItems =====
            modelBuilder.Entity<ShopOrder>()
                .HasMany(so => so.OrderItems)
                .WithOne(oi => oi.ShopOrder)
                .HasForeignKey(oi => oi.ShopOrderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ShopOrder>()
                .Property(so => so.SubtotalAmount)
                .HasPrecision(10, 2);

            // ===== OrderItem ↔ Variant =====
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Variant)
                .WithMany(v => v.OrderItems)
                .HasForeignKey(oi => oi.VariantId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== Payment ↔ Order =====
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.NoAction);

            // ===== Cart ↔ User =====
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId);

            // ===== CartItem ↔ Cart, Variant =====
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Variant)
                .WithMany(v => v.CartItems)
                .HasForeignKey(ci => ci.VariantId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}