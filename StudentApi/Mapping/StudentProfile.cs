using AutoMapper;
using StudentApi.Models;
using StudentApi.DTO_DataTransferObject;


namespace StudentApi.Mapping
{
    public class StudentProfile : Profile
    {
        public StudentProfile() 
        {
            CreateMap<StudentCreateDto, Student>();

            CreateMap<StudentUpdateDto, Student>();

            CreateMap<Student, StudentResponseDto>();
        }
    }
}
