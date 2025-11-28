using Lab1.API.DTOs.CoursesDTOs;

namespace Lab1.Services.Interfaces
{
    public interface ICoursesService
    {
        Task<IEnumerable<CoursesDTO>> GetAllAsync();
        Task<CoursesDTO?> GetByIdAsync(int id);
        Task<CoursesDTO?> GetByNameAsync(string name);
        Task<CoursesDTO> CreateAsync(AddCoursesDTO courseDTO);
        Task<CoursesDTO?> UpdateAsync(int id, AddCoursesDTO courseDTO);
        Task<bool> DeleteAsync(int id);

    }
}
