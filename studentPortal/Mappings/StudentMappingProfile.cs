using AutoMapper;
using studentPortal.DTOs;
using studentPortal.Models;

namespace studentPortal.Mappings
{
    public class StudentMappingProfile : Profile
    {
        public StudentMappingProfile()
        {
            // Student mappings
            CreateMap<Student, GetStudentDto>();
            CreateMap<CreateStudentDto, Student>()
                .ForMember(dest => dest.CarteDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdateStudentDto, Student>();

            // Teacher mappings
            CreateMap<Teacher, GetTeacherDto>();
            CreateMap<CreateTeacherDto, Teacher>()
                .ForMember(dest => dest.CarteDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdateTeacherDto, Teacher>();

            // Course mappings
            CreateMap<Course, GetCourseDto>();
            CreateMap<CreateCourseDto, Course>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdateCourseDto, Course>();

        }
    }
}
