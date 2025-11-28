using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Infrastructure.Repository
{
    public class DepartmentRepository : Repository<Departments>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<Departments?> GetDepartmentsByNameAsync(string departmentName)
        {
            return await _dbSet.FirstOrDefaultAsync(d => d.DepartmentName == departmentName);
        }
    }
}
