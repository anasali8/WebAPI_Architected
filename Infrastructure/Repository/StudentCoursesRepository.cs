using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Infrastructure.Repository
{
    public class StudentCoursesRepository : Repository<StudentCourses>, IStudentCoursesRepository
    {
        public StudentCoursesRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<StudentCourses?> GetByStudentAndCourseIdAsync(int studentId, int courseId)
        {
            var studentCourse = await _dbSet.FindAsync(studentId, courseId);
            return studentCourse;
        }

        public async Task<IEnumerable<StudentCourses>> GetCoursesByStudentIdAsync(int studentId)
        {
            return await _dbSet.Where(sc => sc.StudentId == studentId).ToListAsync();
        }

        public async Task<IEnumerable<StudentCourses>> GetStudentByGradeAndCourseIdAsync(int grade, int courseId)
        {
            return await _dbSet.Where(sc => sc.Grade == grade && sc.CourseId == courseId).ToListAsync();
        }

        public async Task<IEnumerable<StudentCourses>> GetStudentsByCourseIdAsync(int courseId)
        {
            return await _dbSet.Where(sc => sc.CourseId == courseId).ToListAsync();
        }
    }
}
