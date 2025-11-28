using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Infrastructure.Repository
{
    public class StudentRepository : Repository<Students>, IStudentRepository
    {
        public StudentRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Students?> GetStudentByName(string FirstName="", string LastName="")
        {

            return await _dbSet.FirstOrDefaultAsync(id=> id.FirstName.Contains(FirstName?? "") && id.LastName.Contains(LastName??""));
        }
    }
}
