using AutoMapper;
using Lab1.API.DTOs.StudentsCoursesDTOs;
using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Services.Interfaces;

namespace Lab1.Services.Implementations
{
    public class StudentsCoursesService : IStudentCoursesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _map;
        public StudentsCoursesService(IUnitOfWork unitOfWork, IMapper map)
        {
            _unitOfWork = unitOfWork;
            _map = map;
        }
        public async Task<IEnumerable<StudentsCoursesDTOs>> GetAllAsync()
        { 
            var studentsCourses = await _unitOfWork.StudentCourses.GetAllAsync();
            return _map.Map<List<StudentsCoursesDTOs>>(studentsCourses);
        }

        public async Task<StudentsCoursesDTOs?> GetByIdAsync(int id)
        {
            var studentsCourses = await _unitOfWork.StudentCourses.GetByIdAsync(id);
            return _map.Map<StudentsCoursesDTOs>(studentsCourses);
        }

        public async Task<StudentsCoursesDTOs?> GetByStudentAndCourseIdAsync(int studentId, int courseId)
        {
            var studentsCourses = await _unitOfWork.StudentCourses.GetByStudentAndCourseIdAsync(studentId, courseId);
            return _map.Map<StudentsCoursesDTOs>(studentsCourses);
        }

        public async Task<IEnumerable<StudentsCoursesDTOs>> GetCoursesByStudentIdAsync(int studentId)
        {
            var studentsCourses = await _unitOfWork.StudentCourses.GetCoursesByStudentIdAsync(studentId);
            return _map.Map<List<StudentsCoursesDTOs>>(studentsCourses);
        }
        public async Task<IEnumerable<StudentsCoursesDTOs>> GetStudentByGradeAndCourseIdAsync(int grade, int courseId)
        {
            var studentsCourses = await _unitOfWork.StudentCourses.GetStudentByGradeAndCourseIdAsync(grade, courseId);
            return _map.Map<List<StudentsCoursesDTOs>>(studentsCourses);
        }

        public async Task<IEnumerable<StudentsCoursesDTOs>> GetStudentsByCourseIdAsync(int courseId)
        {
            var studentsCourses = await _unitOfWork.StudentCourses.GetStudentsByCourseIdAsync(courseId);
            return _map.Map<List<StudentsCoursesDTOs>>(studentsCourses);
        }
        public async Task<StudentsCoursesDTOs> CreateAsync(AddStudentsCoursesDTOs studentsCourses)
        {
            if (studentsCourses == null)
                throw new ArgumentNullException(nameof(studentsCourses));
            // map DTO to entity
            var StudentsCoursesEntity = _map.Map<StudentCourses>(studentsCourses);

            // add the StudentsCourses
            await _unitOfWork.StudentCourses.AddAsync(StudentsCoursesEntity);
            await _unitOfWork.CompleteAsync();

            // map it back to DTO  
            var result = _map.Map<StudentsCoursesDTOs>(StudentsCoursesEntity);
            return result;
        }

        public async Task<StudentsCoursesDTOs?> UpdateAsync(int id, AddStudentsCoursesDTOs studentsCourses)
        {
            if (studentsCourses == null)
                throw new ArgumentNullException(nameof(studentsCourses));

            // check if the StudentsCourses exists
            var existingStudentsCourses = await _unitOfWork.StudentCourses.GetByIdAsync(id);
            if (existingStudentsCourses == null)
                return null;
            // updated fields from DTO to entity
            existingStudentsCourses.StudentId = studentsCourses.StudentId;
            existingStudentsCourses.CourseId = studentsCourses.CourseId;
            existingStudentsCourses.Grade = studentsCourses.Grade;

            // update the StudentsCourses
            _unitOfWork.StudentCourses.Update(existingStudentsCourses);
            await _unitOfWork.CompleteAsync();

            // map it back to DTO
            var result = _map.Map<StudentsCoursesDTOs>(existingStudentsCourses);
            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingStudentsCourses = await _unitOfWork.StudentCourses.GetByIdAsync(id);
            if (existingStudentsCourses == null)
                return false;

            _unitOfWork.StudentCourses.Delete(existingStudentsCourses);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
