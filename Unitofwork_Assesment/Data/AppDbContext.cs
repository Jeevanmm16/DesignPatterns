using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unitofwork_Assesment.Models;


namespace Unitofwork_Assesment.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public string _connectionstring { get; set; }
        public AppDbContext()
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            _connectionstring = configuration.GetConnectionString("DefaultConnection");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(_connectionstring);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Product>().Property(p => p.Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,2)");


            modelBuilder.Entity<Order>().Property(o => o.CustomerId).IsRequired();
            modelBuilder.Entity<Order>().Property(o => o.OrderDate).IsRequired();


            modelBuilder.Entity<OrderItem>().Property(oi => oi.Quantity).IsRequired();


            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Mouse", Price = 1200 },
                new Product { Id = 2, Name = "Keyboard", Price = 2500 }
            );


            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, CustomerId = 101, OrderDate = new DateTime(2025, 09, 01) },
                new Order { Id = 2, CustomerId = 102, OrderDate = new DateTime(2025, 09, 01) }
            );


            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 2 }, // 2 Mouse
                new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 1 }, // 1 Keyboard
                new OrderItem { Id = 3, OrderId = 2, ProductId = 2, Quantity = 3 }  // 3 Keyboards
            );
        }
    }
}