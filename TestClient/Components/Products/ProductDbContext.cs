using Microsoft.EntityFrameworkCore;

namespace TestClient.Components
{    
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .Property(p => p.ProductId )
                .ValueGeneratedOnAdd(); // Ensures identity behavior
        }

    }

}
