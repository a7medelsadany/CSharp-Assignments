using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(s=>s.Address).HasColumnType("nvarchar(150)");
            builder.Property(s=>s.FName).HasColumnType("nvarchar(50)").IsRequired();
            builder.Property(s=>s.LName).HasColumnType("nvarchar(50)").IsRequired();
            builder.Property(s=>s.Age).IsRequired();

            builder.HasOne(s => s.Department).WithMany(d => d.Students)
                .HasForeignKey(d => d.Dep_Id).IsRequired();
        }
       
    }
}
