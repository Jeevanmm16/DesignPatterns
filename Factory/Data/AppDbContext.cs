using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory.Models;
using Microsoft.Extensions.Configuration;

namespace Factory.Data
{
    public class AppDbContext:DbContext
    {
        public  readonly string connectionstring;
        public DbSet<Order> orders {  get; set; }  
        public DbSet<Customer> customers { get; set; }  

        public AppDbContext()
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            connectionstring = configuration.GetConnectionString("DefaultConnection");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connectionstring);
        }
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Customer>(e =>
            {
                e.HasKey(x => x.CustomerId);
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Email).IsUnique(false); // set true if you want unique emails
            });

            b.Entity<Order>(e =>
            {
                e.HasKey(x => x.OrderId);
                e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
                e.Property(x => x.PaymentMethod).HasMaxLength(50).IsRequired();

                e.HasOne(x => x.Customer)
                 .WithMany(c => c.Orders)
                 .HasForeignKey(x => x.CustomerId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
