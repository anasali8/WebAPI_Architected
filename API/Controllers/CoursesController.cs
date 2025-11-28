using Lab1.API.DTOs.CoursesDTOs;
using Lab1.Core.Models;
using Lab1.Infrastructure.Data;
using Lab1.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;
using System.Threading.Tasks;

namespace Lab1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICoursesService _coursesService;

        public CoursesController(ICoursesService coursesService)
        {
            _coursesService = coursesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _coursesService.GetAllAsync();
            return Ok(courses);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _coursesService.GetByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }
        [HttpGet("byname/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var course = await _coursesService.GetByNameAsync(name);
            if (course == null) return NotFound();
            return Ok(course);
        }
        [HttpPost]
        public async Task<IActionResult> Create(AddCoursesDTO courseDTO)
        {
            if (courseDTO == null) return NotFound();
            var createdCourse = await _coursesService.CreateAsync(courseDTO);
            return Ok(createdCourse);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AddCoursesDTO courseDTO)
        {
            if (courseDTO == null || id != courseDTO.Course_ID) return NotFound();
            var existingCourse = await _coursesService.GetByIdAsync(id);

            if (existingCourse == null) return NotFound();
            var updatedCourse = await _coursesService.UpdateAsync(id, courseDTO);
            return Ok(updatedCourse);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingCourse = await _coursesService.GetByIdAsync(id);
            if (existingCourse == null) return NotFound();
            await _coursesService.DeleteAsync(id);
            return NoContent();
        }

    }
}
