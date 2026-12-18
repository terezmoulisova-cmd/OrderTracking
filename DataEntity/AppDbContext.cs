using Microsoft.EntityFrameworkCore;

namespace DataEntity
{
    public class AppDbContext : DbContext
    {
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=OrderTrackingDb;Trusted_Connection=True;TrustServerCertificate=True;")
                .UseLazyLoadingProxies();

        protected override void OnModelCreating(ModelBuilder b)
        {
            // Jen to, co nejde zapsat anotací: číslování objednávek od 1000
            b.Entity<Order>().Property(o => o.Id).UseIdentityColumn(1000);

            // a uložení měrné jednotky jako text (ks, m, kg)
            b.Entity<Product>().Property(p => p.Unit).HasConversion<string>().HasMaxLength(5);
        }
    }
}
