using Lab1.Core.Models;

namespace Lab1.Core.Interfaces
{
    public interface IStudentRepository : IRepository<Students>
    {
        Task<Students?> GetStudentByName(string FirstName="", string LastName ="");
    }
}
