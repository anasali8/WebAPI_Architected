using AutoMapper;
using Lab1.API.DTOs.CoursesDTOs;
using Lab1.API.DTOs.DepartmentDTOs;
using Lab1.API.DTOs.StudentsCoursesDTOs;
using Lab1.API.DTOs.StudentsDTOs;
using Lab1.Core.Models;

namespace Lab1.API.Mapping
{
    public class DomainProfile : Profile
    {
        public DomainProfile() 
        {
            // Department mappings
            CreateMap<Departments, DepartmentDTO>().ReverseMap();

            // Courses mappings
            CreateMap<Courses, CoursesDTO>().AfterMap((src, dest) =>
            {
                dest.DepartmentName = src.Department?.DepartmentName;
            }).ReverseMap();
            CreateMap<Courses, AddCoursesDTO>().ReverseMap();

            // student mappings
            CreateMap<Students, StudentDTO>().AfterMap((src, des) =>
            {
                des.FullName = $"{src.FirstName} {src.LastName}";
                des.DepartmentName = src.Department?.DepartmentName;
            }).ReverseMap();
            CreateMap<Students, AddStudentDTO>().ReverseMap();

            // student course mappings
            CreateMap<StudentCourses, StudentsCoursesDTOs>()
                .AfterMap((src, dest) =>
                {
                    dest.StudentName = $"{src.Student?.FirstName} {src.Student?.LastName}";
                    dest.CourseName = src.Course?.Course_Name;
                }).ReverseMap();
            CreateMap<StudentCourses, AddStudentsCoursesDTOs>().ReverseMap();


        }

    }
}
