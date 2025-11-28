using Lab1.API.DTOs.DepartmentDTOs;
using Lab1.Core.Models;

namespace Lab1.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDTO>> GetAllAsync();
        Task<DepartmentDTO?> GetByIdAsync(int id);
        Task<   DepartmentDTO> CreateAsync(DepartmentDTO department);
        Task<DepartmentDTO?> UpdateAsync(int id,  DepartmentDTO department);
        Task<bool> DeleteAsync(int id);
    }
}
