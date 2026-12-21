using Microsoft.EntityFrameworkCore;
using CatalogApi.Server.Models;

namespace CatalogApi.Server.Data
{
    public class CatalogApiDbContext : DbContext
    {
        public CatalogApiDbContext(DbContextOptions<CatalogApiDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}