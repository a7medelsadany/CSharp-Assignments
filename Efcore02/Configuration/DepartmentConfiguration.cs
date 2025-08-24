using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d=>d.Name).HasColumnType("nvarchar(100)").IsRequired();
            builder.HasIndex(d=>d.Name).IsUnique();
            builder.Property(d=>d.HiringDate).HasColumnType("date").IsRequired();
            builder.HasCheckConstraint("CK_Employee_HiringDate", "HiringDate <= GETDATE()");

            builder.HasOne(i => i.instructor).WithMany()
                .HasForeignKey(i => i.Ins_Id);
        }
    }
}
