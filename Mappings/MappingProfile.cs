using AutoMapper;
using backend_task.Models;
using backend_task.DTOs;

namespace backend_task.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Student Mappings
            CreateMap<Student, StudentResponseDTO>();
            CreateMap<StudentCreateDTO, Student>();
            CreateMap<StudentUpdateDTO, Student>();

            // Course Mappings
            CreateMap<Course, CourseResponseDTO>();
            CreateMap<CourseCreateDTO, Course>();
            CreateMap<CourseUpdateDTO, Course>();

            // User Mappings
            CreateMap<User, UserResponseDTO>();
            CreateMap<UserRegisterDTO, User>();
        }
    }
}
