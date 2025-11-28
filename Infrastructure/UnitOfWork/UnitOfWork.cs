using Lab1.Core.Interfaces;
using Lab1.Infrastructure.Data;

namespace Lab1.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IStudentRepository Students { get; }
        public IDepartmentRepository Departments { get; }
        public ICourseRepository Courses { get; }
        public IStudentCoursesRepository StudentCourses { get; }

        public UnitOfWork(AppDbContext context,
                          IStudentRepository studentRepository,
                          IDepartmentRepository departmentRepository,
                          ICourseRepository courseRepository,
                          IStudentCoursesRepository studentCoursesRepository)
        {
            _context = context;
            Students = studentRepository;
            Departments = departmentRepository;
            Courses = courseRepository;
            StudentCourses = studentCoursesRepository;
        }



        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
