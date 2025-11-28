using Lab1.API.DTOs.StudentsCoursesDTOs;
using Lab1.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lab1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsCoursesController : ControllerBase
    {
        private readonly IStudentCoursesService _studentCoursesService;
        public StudentsCoursesController(IStudentCoursesService studentCoursesService)
        {
            _studentCoursesService = studentCoursesService;
        }


        // finish the controller with functions in the service
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var studentCourses = await _studentCoursesService.GetAllAsync();
            return Ok(studentCourses);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var studentCourse = await _studentCoursesService.GetByIdAsync(id);
            if (studentCourse == null) return NotFound();
            return Ok(studentCourse);

        }
        // get by student id 
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            var studentCourses = await _studentCoursesService.GetCoursesByStudentIdAsync(studentId);
            return Ok(studentCourses);
        }
        // get by course id
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourseId(int courseId)
        {
            var studentCourses = await _studentCoursesService.GetStudentsByCourseIdAsync(courseId);
            return Ok(studentCourses);
        }
        // get by grade and course id
        [HttpGet("course/{courseId}/grade/{grade}")]
        public async Task<IActionResult> GetByGradeAndCourseId(int courseId, int grade)
        {
            var studentCourses = await _studentCoursesService.GetStudentByGradeAndCourseIdAsync(grade, courseId);
            return Ok(studentCourses);
        }
        // get by student id and course id
        [HttpGet("student/{studentId}/course/{courseId}")]
        public async Task<IActionResult> GetByStudentAndCourseId(int studentId, int courseId)
        {
            var studentCourse = await _studentCoursesService.GetByStudentAndCourseIdAsync(studentId, courseId);
            if (studentCourse == null) return NotFound();
            return Ok(studentCourse);
        }

        // create
        [HttpPost]
        public async Task<IActionResult> Create(AddStudentsCoursesDTOs studentCourseDTO)
        {
            if (studentCourseDTO == null) return NotFound();
            var createdStudentCourse = await _studentCoursesService.CreateAsync(studentCourseDTO);
            return Ok(createdStudentCourse);
        }
        // update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AddStudentsCoursesDTOs studentCourseDTO)
        {
            if (studentCourseDTO == null || id != studentCourseDTO.StudentId) return NotFound();
            var existingStudentCourse = await _studentCoursesService.GetByIdAsync(id);
            if (existingStudentCourse == null) return NotFound();
            var updatedStudentCourse = await _studentCoursesService.UpdateAsync(id, studentCourseDTO);
            return Ok(updatedStudentCourse);
        }
        // delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingStudentCourse = await _studentCoursesService.GetByIdAsync(id);
            if (existingStudentCourse == null) return NotFound();
            await _studentCoursesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
