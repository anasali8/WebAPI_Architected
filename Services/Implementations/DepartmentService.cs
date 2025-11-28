using AutoMapper;
using Lab1.API.DTOs.DepartmentDTOs;
using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Migrations;
using Lab1.Services.Interfaces;

namespace Lab1.Services.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _map;
        public DepartmentService(IUnitOfWork unitOfWork, IMapper map)
        {
            _unitOfWork = unitOfWork;
            _map = map;
        }

        public async Task<DepartmentDTO> CreateAsync(DepartmentDTO departmentDto)
        {
            if (departmentDto == null)
                throw new ArgumentNullException(nameof(departmentDto));
            // check if the name Exist
            var dept = await _unitOfWork.Departments.GetDepartmentsByNameAsync(departmentDto == null?  "": departmentDto.DepartmentName);
            if (dept != null)
                throw new ArgumentException("Department already exists");

            // map DTO to entity
            var Department = _map.Map<Departments>(departmentDto);

            // add the department
            await _unitOfWork.Departments.AddAsync(Department);
            await _unitOfWork.CompleteAsync();

            // after adding the department, map it back to DTO  
            var result = _map.Map<DepartmentDTO>(Department);
            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // get the department
            var dept = await _unitOfWork.Departments.GetByIdAsync(id);
            if (dept == null)
                return false;

            _unitOfWork.Departments.Delete(dept);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<DepartmentDTO>> GetAllAsync()
        {
            var departments = await _unitOfWork.Departments.GetAllAsync();

            // then map entities to DTOs
            var DeptDTOs = _map.Map<IEnumerable<DepartmentDTO>>(departments);

            return DeptDTOs;
        }

        public async Task<DepartmentDTO?> GetByIdAsync(int id)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id);

            // then map entities to DTOs
            var DeptDTOs = _map.Map<DepartmentDTO>(department);

            return DeptDTOs;
        }

        public async Task<DepartmentDTO?> UpdateAsync(int id, DepartmentDTO department)
        {
            var existing = await _unitOfWork.Departments.GetByIdAsync(id);
            if (existing == null) return null;

            existing.DepartmentName = department.DepartmentName;
            existing.DepartmentDescription = department.DepartmentDescription;
            _unitOfWork.Departments.Update(existing);
            await _unitOfWork.CompleteAsync();

            // map back to DTO
            var result = _map.Map<DepartmentDTO>(existing);
            return result;
        }
    }
}
