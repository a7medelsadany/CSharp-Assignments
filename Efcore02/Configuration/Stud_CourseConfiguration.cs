using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class Stud_CourseConfiguration : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {
            builder.HasKey(sc => new { sc.stud_ID, sc.Course_ID });

            builder.HasOne(sc => sc.Student).WithMany()
                .HasForeignKey(sc => sc.stud_ID).IsRequired();

            builder.HasOne(sc => sc.Course).WithMany()
                .HasForeignKey(sc => sc.Course_ID).IsRequired();

            builder.HasCheckConstraint("CK_Stud_Course_Grade", "[Grade] >= 0 AND [Grade] <= 100");


        }
    }
}
