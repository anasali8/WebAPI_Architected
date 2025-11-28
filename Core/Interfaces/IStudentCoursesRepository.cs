using Lab1.Core.Models;

namespace Lab1.Core.Interfaces
{
    public interface IStudentCoursesRepository : IRepository<StudentCourses>
    {
        public Task<StudentCourses?> GetByStudentAndCourseIdAsync(int studentId, int courseId);
        public Task<IEnumerable<StudentCourses>> GetCoursesByStudentIdAsync(int studentId);
        public Task<IEnumerable<StudentCourses>> GetStudentsByCourseIdAsync(int courseId);
        // get student courses by grade and course id
        public Task<IEnumerable<StudentCourses>> GetStudentByGradeAndCourseIdAsync(int grade, int courseId);

    }
}
