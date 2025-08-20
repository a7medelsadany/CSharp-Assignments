using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFFCore.Data.models
{
    internal class CompanyDbContext : DbContext
    {
        //CompanyDbContext():base()
        //{
        
        //}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Company01;trusted_connection=true;trustservercertificate=true");
        }

        public DbSet<Employee> Employees { get; set; }


    }
}
