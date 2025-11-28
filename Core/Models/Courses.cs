namespace Lab1.Core.Models
{
    public class Courses
    {
        public int Course_ID { get; set; }
        public string? Course_Name { get; set; }
        public string? Course_Description { get; set; }
        public int Course_Duration { get; set; }
        public int DeptID { get; set; }
        // navigation property
        public virtual Departments? Department { get; set; }
        public virtual ICollection<StudentCourses>? StudentCourses { get; set; } = new List<StudentCourses>();
    }
}
