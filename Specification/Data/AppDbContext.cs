using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Specification.Model;

namespace Specification.Data
{
    public class AppDbContext:DbContext
    {
        public readonly string ConnectionString;
        public DbSet<Person> Persons { get; set; }
        public AppDbContext()
        {
            var configuration=new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           optionsBuilder.UseSqlServer(ConnectionString);
        }
    }
}
