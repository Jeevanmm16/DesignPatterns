using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SpecEf.Model;

namespace SpecEf.Data
{
    public class AppDbContext : DbContext
    {
        public readonly string ConnectionString;

        public DbSet<Product> items { get; set; }

        public AppDbContext()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed some initial products
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Mouse", Price = 1200 },
                new Product { ProductId = 2, Name = "Laptop", Price = 60000 },
                new Product { ProductId = 3, Name = "Keyboard", Price = 1500 },
                new Product { ProductId = 4, Name = "Monitor", Price = 10000 }
            );
        }
    }
}
