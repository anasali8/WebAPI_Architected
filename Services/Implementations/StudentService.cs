using AutoMapper;
using Lab1.API.DTOs.StudentsDTOs;
using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Services.Interfaces;

namespace Lab1.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _map;
        public StudentService(IUnitOfWork unitOfWork, IMapper map)
        {
            _unitOfWork = unitOfWork;
            _map = map;
        }
     

        public async Task<IEnumerable<StudentDTO>> GetAllStudentsAsync()
        {
            // get all students from the database
            var students = await _unitOfWork.Students.GetAllAsync();

            // map entities to DTOs
            return _map.Map<IEnumerable<StudentDTO>>(students);
        }

        public async Task<StudentDTO?> GetStudentByIdAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
                return null;
            return _map.Map<StudentDTO>(student);
        }

        public async Task<StudentDTO?> GetStudentByNameAsync(string FirstName="", string LastName="")
        {
            var student = await _unitOfWork.Students.GetStudentByName(FirstName, LastName);
            if (student == null)
                return null;

            return _map.Map<StudentDTO>(student);
        }
        public async Task<StudentDTO> CreateStudentAsync(AddStudentDTO studentDto)
        {
            if (studentDto == null)
                throw new ArgumentNullException(nameof(studentDto));

            // map DTO to entity
            var studentEntity = _map.Map<Students>(studentDto);
            
            // add entity to the database
            await _unitOfWork.Students.AddAsync(studentEntity);
            await _unitOfWork.CompleteAsync();

            // map entity back to DTO
            return _map.Map<StudentDTO>(studentEntity);
        }
        public async Task<StudentDTO?> UpdateStudentAsync(int id, AddStudentDTO studentDto)
        {
            if (studentDto == null)
                throw new ArgumentNullException(nameof(studentDto));
            var existingStudent = await _unitOfWork.Students.GetByIdAsync(id);
            if (existingStudent == null)
                return null;
            // map updated fields from DTO to entity
            _map.Map(studentDto, existingStudent);
            _unitOfWork.Students.Update(existingStudent);
            await _unitOfWork.CompleteAsync();
            return _map.Map<StudentDTO>(existingStudent);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var existingStudent = await _unitOfWork.Students.GetByIdAsync(id);
            if (existingStudent == null)
                return false;

            _unitOfWork.Students.Delete(existingStudent);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
