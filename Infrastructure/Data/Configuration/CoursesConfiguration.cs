using Lab1.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lab1.Infrastructure.Data.Configuration
{
    public class CoursesConfiguration : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.ToTable("Courses");
            builder.HasKey(c => c.Course_ID);
            builder.Property(c => c.Course_Name).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Course_Description).HasMaxLength(500);
            builder.Property(c => c.Course_Duration).IsRequired();
        }
    }
    
}
