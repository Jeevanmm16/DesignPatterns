using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SpecEfDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SpecEfDemo.Data
{
    public class AppDbContext : DbContext
    {
        public string ConnectionString;
        public DbSet<Product> Products { get; set; }

        public AppDbContext()
            
        {
            var configuration=new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Mouse", Price = 1200 },
                new Product { ProductId = 2, Name = "Laptop", Price = 60000 }
            );

           
        }
    }
}

