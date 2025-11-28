namespace Lab1.Core.Models
{
    public class Departments
    {
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? DepartmentDescription { get; set; }
        public virtual ICollection<Courses>? Courses { get; set; } = new List<Courses>();
        public virtual ICollection<Students>? Students { get; set; } = new List<Students>();
    }
}
