using Efcore02.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.Configuration
{
    internal class TopicConfiguration : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
           builder.Property(t=>t.Name).HasColumnType("nvarchar(100)").IsRequired();
              builder.HasIndex(t=>t.Name).IsUnique();
        }
    }
}
