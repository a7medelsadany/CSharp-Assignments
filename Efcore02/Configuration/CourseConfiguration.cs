using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(c=>c.Duration).IsRequired();
            builder.HasCheckConstraint("CK_Course_Duration", "Duration > 0");
            builder.Property(c=>c.Name).HasColumnType("nvarchar(100)").IsRequired();
            builder.HasIndex(c => c.Name).IsUnique();
            builder.Property(c=>c.Description).HasColumnType("nvarchar(255)");
            builder.HasOne(c => c.Topic).WithMany()
                .HasForeignKey(c => c.TopicId).IsRequired();
        }
    }
}
