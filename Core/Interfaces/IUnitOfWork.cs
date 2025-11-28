namespace Lab1.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        public IStudentRepository Students { get; }
        public IDepartmentRepository Departments { get; }
        public ICourseRepository Courses { get; }
        public IStudentCoursesRepository StudentCourses { get; }
        Task<int> CompleteAsync();

    }
}
