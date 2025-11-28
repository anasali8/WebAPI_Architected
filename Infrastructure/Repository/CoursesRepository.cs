using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Infrastructure.Repository
{
    public class CoursesRepository : Repository<Courses> , ICourseRepository
    {
        public CoursesRepository(AppDbContext context) : base(context)
        {
        }
        public Task<Courses?> GetByNameAsync(string name)
        {
            return _dbSet.FirstOrDefaultAsync(c => c.Course_Name == name);
        }
    }
}
