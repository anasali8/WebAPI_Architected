using Lab1.Core.Models;

namespace Lab1.Core.Interfaces
{
    public interface ICourseRepository : IRepository<Courses>
    {
        // get by ID
        Task<Courses?> GetByNameAsync(string name);
    }
}
