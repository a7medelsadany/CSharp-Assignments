using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class Course_InstConfiguration : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.HasKey(ci => new {ci.Course_ID,ci.inst_ID});

            builder.HasOne(ci => ci.Course).WithMany()
                .HasForeignKey(ci => ci.Course_ID).IsRequired();

            builder.HasOne(ci => ci.Instructor).WithMany()
                .HasForeignKey(ci=>ci.inst_ID).IsRequired();

            builder.HasCheckConstraint("ch_elevate","evaluate between 1 and 10");
        }
    }
}
