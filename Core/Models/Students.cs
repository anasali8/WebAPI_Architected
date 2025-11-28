namespace Lab1.Core.Models
{
    public class Students
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int? DeptID { get; set; }
        // navigation property
        public virtual Departments? Department { get; set; }
        public virtual ICollection<StudentCourses>? StudentCourses { get; set; } = new List<StudentCourses>();

    }
}
