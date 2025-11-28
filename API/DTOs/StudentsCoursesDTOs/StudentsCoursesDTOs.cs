namespace Lab1.API.DTOs.StudentsCoursesDTOs
{
    public class StudentsCoursesDTOs
    {
        public int StudentCourseId { get; set; }
        public string? StudentName { get; set; }
        public string? CourseName { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public int? Grade { get; set; }
    }
}
