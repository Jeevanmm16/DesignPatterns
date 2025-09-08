using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Without_Unit.Model;

namespace Without_Unit.Data
{
    public class AppDbContext:DbContext
    {
        public string ConnectionString;

        public DbSet<Account> accounts {  get; set; }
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
            modelBuilder.Entity<Account>().HasData(
                new Account { Id = 1, Name = "Alice", Balance = 1000.0 },
                new Account { Id = 2, Name = "Bob", Balance = 200.0 }
            );
        }
    }
}
