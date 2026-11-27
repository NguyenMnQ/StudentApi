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

            CreateMap<Student, StudentResponseDto>()
                .ForMember(
                    dest => dest.ClassName,
                    opt => opt.MapFrom(
                        src => src.Class != null
                            ? src.Class.ClassName
                            : "Chưa phân lớp"
                    )
                );
        }
    }
}
