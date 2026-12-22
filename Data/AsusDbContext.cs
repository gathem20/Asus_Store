using Asus.Models.Accessories;
using Asus.Models.Cart;
using Asus.Models.Cases;
using Asus.Models.Categories;
using Asus.Models.Cooling;
using Asus.Models.Desktops;
using Asus.Models.GraphicsCard;
using Asus.Models.Identity;
using Asus.Models.Laptops;
using Asus.Models.Monitors;
using Asus.Models.Motherboards;
using Asus.Models.Orders;
using Asus.Models.PowerSupplies;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Asus.Data
{
    public class AsusDbContext : IdentityDbContext<ApplicationUser>
    {
        public AsusDbContext(DbContextOptions<AsusDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<LaptopsCategory> LaptopsCategories { get; set; }
        public DbSet<Laptop> Laptops { get; set; }
        public DbSet<GamingLaptop> GamingLaptops { get; set; }
        public DbSet<BusinessLaptop> BusinessLaptops { get; set; }
        public DbSet<WorkStationLaptop> WorkStationLaptops { get; set; }
        public DbSet<AccessoriesCategory> AccessoriesCategories { get; set; }
        public DbSet<GamePads> GamePads { get; set; }
        public DbSet<Mouses> Mouses { get; set; }
        public DbSet<MousePads> MousePads { get; set; }
        public DbSet<HeadSets> HeadSets { get; set; }
        public DbSet<GpuHolder> GpuHolders { get; set; }
        public DbSet<Keyboards> Keyboards { get; set; }
        public DbSet<DesktopCategory> DesktopCategories { get; set; }
        public DbSet<DesktopPc> DesktopPcs { get; set; }
        public DbSet<GamingPc> GamingPcs { get; set; }
        public DbSet<WorkStationPC> WorkStationsPc { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<GraphicCard> GraphicCards { get; set; }
        public DbSet<CoolingCategory> Coolings { get; set; }
        public DbSet<AirCooling> AirCoolings { get; set; }
        public DbSet<LiquidCooling> LiquidCoolings { get; set; }
        public DbSet<Asus.Models.Monitors.Monitor> Monitors { get; set; }
        public DbSet<Motherboard> Motherboards { get; set; }
        public DbSet<PowerSupply> PowerSupplies { get; set; }

        
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(t => t.GetProperties())
                         .Where(p => p.ClrType == typeof(decimal)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }

            
            foreach (var fk in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(t => t.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne(i => i.Cart)
                .HasForeignKey(i => i.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            modelBuilder.Entity<Cart>()
                .HasIndex(c => c.UserId)
                .IsUnique();
        }
    }
}