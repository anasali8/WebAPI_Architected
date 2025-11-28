using Lab1.API.DTOs.StudentsCoursesDTOs;

namespace Lab1.Services.Interfaces
{
    public interface IStudentCoursesService
    {
        Task<IEnumerable<StudentsCoursesDTOs>> GetAllAsync();
        Task<StudentsCoursesDTOs?> GetByIdAsync(int id);
        Task<StudentsCoursesDTOs?> GetByStudentAndCourseIdAsync(int studentId, int courseId);
        Task<IEnumerable<StudentsCoursesDTOs>> GetCoursesByStudentIdAsync(int studentId);
        Task<IEnumerable<StudentsCoursesDTOs>> GetStudentsByCourseIdAsync(int courseId);
        Task<IEnumerable<StudentsCoursesDTOs>> GetStudentByGradeAndCourseIdAsync(int grade, int courseId);
        Task<StudentsCoursesDTOs> CreateAsync(AddStudentsCoursesDTOs studentsCourses);
        Task<StudentsCoursesDTOs?> UpdateAsync(int id, AddStudentsCoursesDTOs studentsCourses);
        Task<bool> DeleteAsync(int id);
    }
}
