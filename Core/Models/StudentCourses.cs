namespace Lab1.Core.Models
{
    public class StudentCourses
    {
        public int studentCourseId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public int? Grade { get; set; }

        // Navigation properties
        public virtual Students Student { get; set; }
        public virtual Courses Course { get; set; }

    }
}
