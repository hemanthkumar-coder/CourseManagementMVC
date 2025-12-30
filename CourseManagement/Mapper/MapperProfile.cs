using AutoMapper;
using CourseManagement.DTOs;
using CourseManagement.Models;

namespace CourseManagement.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDto>().ReverseMap();
        }
    }
}
