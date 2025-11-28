using Lab1.API.DTOs.StudentsDTOs;

namespace Lab1.Services.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDTO>> GetAllStudentsAsync();
        Task<StudentDTO?> GetStudentByIdAsync(int id);
        Task<StudentDTO?> GetStudentByNameAsync(string FirstName= "", string LastName="");
        Task<StudentDTO> CreateStudentAsync(AddStudentDTO studentDto);
        Task<StudentDTO?> UpdateStudentAsync(int id, AddStudentDTO studentDto);
        Task<bool> DeleteStudentAsync(int id);

    }
}
