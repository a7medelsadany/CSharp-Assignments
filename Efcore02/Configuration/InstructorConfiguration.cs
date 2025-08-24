using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.Property(i => i.Name).HasColumnType("nvarchar(100)").IsRequired();
            builder.Property(i => i.Salary).HasColumnType("decimal(10,2)").IsRequired();
            builder.HasCheckConstraint("ch_instrctor_salary", "Salary>0");
            builder.Property(i => i.Address).HasColumnType("nvarchar(150)");
            builder.Property(i=>i.HourRateBouns).HasColumnType("decimal(10,2)").HasDefaultValue(0);
            builder.HasCheckConstraint("ch_instrctor_bouns", "HourRateBouns>=0");
            builder.HasOne(i=>i.Department).WithMany().HasForeignKey(i=>i.Dept_Id).IsRequired();
        }
    }
}
