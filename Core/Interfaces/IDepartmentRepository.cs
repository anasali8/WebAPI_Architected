using Lab1.Core.Models;

namespace Lab1.Core.Interfaces
{
    public interface IDepartmentRepository : IRepository<Departments>
    {

        Task<Departments?> GetDepartmentsByNameAsync(string departmentName);


    }
}
