using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Data
{
    public class itiDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        optionsBuilder.UseSqlServer("Server=.;Database=iti01;trusted_connection=True;trustservercertificate=true");
        optionsBuilder.UseLazyLoadingProxies();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(itiDbContext).Assembly);
        }
       public DbSet<models.Employee> Employees { get; set; } = null!;
        public DbSet<models.Department> Departments { get; set; } = null!;

    }
}
