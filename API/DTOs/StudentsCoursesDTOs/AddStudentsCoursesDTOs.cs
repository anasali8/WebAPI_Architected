namespace Lab1.API.DTOs.StudentsCoursesDTOs
{
    public class AddStudentsCoursesDTOs
    {
        public int StudentCourseId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public int? Grade { get; set; }
    }
}
