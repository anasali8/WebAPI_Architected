using Lab1.API.DTOs.DepartmentDTOs;
using Lab1.Core.Models;
using Lab1.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lab1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;
        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _service.GetAllAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await _service.GetByIdAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(DepartmentDTO department)
        {
            if (department == null) return NotFound();

            // call the service to create a new department
            var createdDepartment = await _service.CreateAsync(department);

            return Ok(createdDepartment);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, DepartmentDTO department)
        {
            if (department == null || id != department.DepartmentID) return NotFound();
            // check if the department exists
            var existingDepartment = await _service.GetByIdAsync(id);
            if (existingDepartment == null) return NotFound();
            // call the service to update the department
            var updatedDepartment = await _service.UpdateAsync(id, department);
            return Ok(updatedDepartment);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var existingDepartment = await _service.GetByIdAsync(id);
            if (existingDepartment == null) return NotFound();
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
