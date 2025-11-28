using Lab1.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lab1.Infrastructure.Data.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Students>
    {
        public void Configure(EntityTypeBuilder<Students> builder)
        {

            builder.HasKey(s => s.Id);
            builder.Property(s => s.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(s => s.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(s => s.PhoneNumber)
                .HasMaxLength(15);
            builder.Property(s => s.Address)
                .HasMaxLength(200);

            // relationships
            builder.HasMany(s => s.StudentCourses)
                .WithOne(sc => sc.Student)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Departments>()
                .WithMany()
                .HasForeignKey(s => s.DeptID)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
