using Lab1.Core.Models;
using Lab1.Infrastructure.Data.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Courses> Courses { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<StudentCourses> StudentCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>(entity=> entity.ToTable("Users"));

            modelBuilder.Entity<IdentityRole>(e=>e.ToTable("Roles"));
            modelBuilder.Entity<IdentityUserClaim<string>>(e=>e.ToTable("UserClaims"));
            modelBuilder.Entity<IdentityUserRole<string>>(e => e.ToTable("UserRoles"));
            modelBuilder.Entity<IdentityUserToken<string>>(e => e.ToTable("UserToken"));
            modelBuilder.Entity<IdentityUserLogin<string>>(e => e.ToTable("UserLogin"));
            modelBuilder.Entity<IdentityRoleClaim<string>>(e => e.ToTable("RoleClaims"));

            modelBuilder.ApplyConfiguration(new CoursesConfiguration());
            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfiguration(new StudentCoursesConfiguration());
        }

    }
}
