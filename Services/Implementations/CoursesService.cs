using AutoMapper;
using Lab1.API.DTOs.CoursesDTOs;
using Lab1.Core.Interfaces;
using Lab1.Core.Models;
using Lab1.Services.Interfaces;


namespace Lab1.Services.Implementations
{
    public class CoursesService : ICoursesService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapp;

        public CoursesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapp = mapper;
        }

  
        public async Task<IEnumerable<CoursesDTO>> GetAllAsync()
        {
            var courses = await unitOfWork.Courses.GetAllAsync();

            // mapping entities to DTOs
            var courseDTOs = mapp.Map<List<CoursesDTO>>(courses.ToList());

            return courseDTOs;
        }

        public async Task<CoursesDTO?> GetByIdAsync(int id)
        {
            var course = await unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
            {
                return null;
            }
            // map entity to DTO
            var courseDTO = mapp.Map<CoursesDTO>(course);
            return courseDTO;
        }

        public async Task<CoursesDTO?> GetByNameAsync(string name)
        {
            var course = await unitOfWork.Courses.GetByNameAsync(name);
            if (course == null)
            {
                return null;
            }
            // map entity to DTO
            var courseDTO = mapp.Map<CoursesDTO>(course);
            return courseDTO;
        }


        public async Task<CoursesDTO> CreateAsync(AddCoursesDTO courseDto)
        {
            if (courseDto == null)
            {
                throw new ArgumentNullException(nameof(courseDto));
            }
            // map DTO to entity
            var courseEntity = mapp.Map<Courses>(courseDto);
            // add the course
            await unitOfWork.Courses.AddAsync(courseEntity);
            await unitOfWork.CompleteAsync();

            // map back to DTO (read Dto)
            var result = mapp.Map<CoursesDTO>(courseEntity);
            return result;
        }

        public async Task<CoursesDTO?> UpdateAsync(int id, AddCoursesDTO courseDTO)
        {
            if (courseDTO == null)
            {
                throw new ArgumentNullException(nameof(courseDTO));
            }

            var courseEntity = await unitOfWork.Courses.GetByIdAsync(id);
            if (courseEntity == null)
            {
                return null;
            }

            // update the entity's properties
            courseEntity.Course_Name = courseDTO.Course_Name;
            courseEntity.Course_Description = courseDTO.Course_Description;
            courseEntity.Course_Duration = courseDTO.Course_Duration;
            courseEntity.DeptID = courseDTO.DeptID;
            unitOfWork.Courses.Update(courseEntity);
            await unitOfWork.CompleteAsync();

            // map back to DTO (read Dto)
            var result = mapp.Map<CoursesDTO>(courseEntity);
            return result;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var course = await unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
                return false;

            unitOfWork.Courses.Delete(course);
            await unitOfWork.CompleteAsync();
            return true;
        }
    }
}
