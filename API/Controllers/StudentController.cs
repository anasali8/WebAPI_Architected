using Lab1.API.DTOs.StudentsDTOs;
using Lab1.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lab1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents(int pageNumber = 1, int pageSize = 10)
        {
            var students = await _studentService.GetAllStudentsAsync();
            if (students == null) return Ok();
            var totalStudents = students.Count();
            var item = students
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return Ok(item);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null) return NotFound();
            return Ok(student);
        }
        [HttpGet("byname/{name}")]
        public async Task<IActionResult> GetStudentByName(string name)
        {
            var student = await _studentService.GetStudentByNameAsync(name);
            if (student == null) return NotFound();
            return Ok(student);
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudent(AddStudentDTO studentDTO)
        {
            if (studentDTO == null) return NotFound();
            var createdStudent = await _studentService.CreateStudentAsync(studentDTO);
            return Ok(createdStudent);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, AddStudentDTO studentDTO)
        {
            if (studentDTO == null || id != studentDTO.Id) return NotFound();
            var existingStudent = await _studentService.GetStudentByIdAsync(id);
            if (existingStudent == null) return NotFound();
            var updatedStudent = await _studentService.UpdateStudentAsync(id, studentDTO);
            return Ok(updatedStudent);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var existingStudent = await _studentService.GetStudentByIdAsync(id);
            if (existingStudent == null) return NotFound();
            await _studentService.DeleteStudentAsync(id);
            return NoContent();
        }
    }
}
