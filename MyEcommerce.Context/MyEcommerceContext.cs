

using Microsoft.EntityFrameworkCore;
using MyEcommerce.Models;

namespace MyEcommerce.Context
{
    public class MyEcommerceContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=MY-DESKTOP;Initial Catalog=Onion_MyEcommerceNew;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
              new Category { Id = 1, Name = "Electronics", Descreption = "Devices and gadgets" },
              new Category { Id = 2, Name = "Clothing", Descreption = "Fashion and wearables" },
              new Category { Id = 3, Name = "Food", Descreption = "Groceries and snacks" }
          );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "Dell XPS 15", UnitOfStock = 50, UnitOfPrice = 1500, CategoryId = 1 },
                new Product { Id = 2, Name = "Smartphone", Description = "Samsung Galaxy S24", UnitOfStock = 100, UnitOfPrice = 1200, CategoryId = 1 },
                new Product { Id = 3, Name = "T-Shirt", Description = "Cotton T-Shirt", UnitOfStock = 200, UnitOfPrice = 25, CategoryId = 2 },
                new Product { Id = 4, Name = "Jeans", Description = "Blue Denim", UnitOfStock = 150, UnitOfPrice = 40, CategoryId = 2 },
                new Product { Id = 5, Name = "Chips", Description = "Lays Classic", UnitOfStock = 500, UnitOfPrice = 2.5, CategoryId = 3 }
            );
        }
    }
}
