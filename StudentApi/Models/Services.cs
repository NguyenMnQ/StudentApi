using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTO_DataTransferObject;
using StudentApi.Models;
using StudentApi.Repositories;

namespace StudentApi.Services
{
    public interface IStudentService
    {
        Task<List<StudentResponseDto>> GetAllAsync();

        Task<StudentResponseDto?> GetByIdAsync(int id);

        Task<StudentResponseDto> AddAsync(StudentCreateDto dto);

        Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto);

        Task<bool> DeleteAsync(int id);
        Task<List<StudentResponseDto>> SearchAsync(string name);
        Task<List<StudentResponseDto>> FilterByScoreAsync(double score);
        Task<List<StudentResponseDto>> SortByScoreAsync();
        Task<object> GetPagedAsync(int page, int pageSize);
    }
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;
        public StudentService(IStudentRepository studentRepository, IMapper mapper)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
        }

        public async Task<List<StudentResponseDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();

            return _mapper.Map<List<StudentResponseDto>>(students);
        }

        public async Task<StudentResponseDto?> GetByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return null;

            return _mapper.Map<StudentResponseDto>(student);
        }

        public async Task<StudentResponseDto> AddAsync(StudentCreateDto dto)
        {
            var student = _mapper.Map<Student>(dto);

            await _studentRepository.AddAsync(student);

            await _studentRepository.SaveChangeAsync();

            return _mapper.Map<StudentResponseDto>(student);
        }

        public async Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return null;
            }

            _mapper.Map(dto, student);

            await _studentRepository.UpdateAsync(student);

            await _studentRepository.SaveChangeAsync();

            return _mapper.Map<StudentResponseDto>(student);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return false;
            }

            await _studentRepository.DeleteAsync(student);

            await _studentRepository.SaveChangeAsync();

            return true;
        }
        public async Task<List<StudentResponseDto>> SearchAsync(string name)
        {
            var students = await _studentRepository.SearchAsync(name);

            return _mapper.Map<List<StudentResponseDto>>(students);
        }

        public async Task<List<StudentResponseDto>> FilterByScoreAsync(double score)
        {
            var student = await _studentRepository.FilterByScoreAsync(score);

            return _mapper.Map<List<StudentResponseDto>>(student);
        }

        public async Task<List<StudentResponseDto>> SortByScoreAsync()
        {
            var students = await _studentRepository.SortByScoreAsync();

            return _mapper.Map<List<StudentResponseDto>>(students);
        }
        public async Task<object> GetPagedAsync(int page, int pageSize)
        {
            var students = await _studentRepository.GetPagedAsync(page, pageSize);

            var totalStudents = await _studentRepository.CountAsync();
            
            var studentDtos = _mapper.Map<List<StudentResponseDto>>(students);

            return new
            {
                page,
                pageSize,
                totalStudents,
                totalPages = (int)Math.Ceiling((double)totalStudents / pageSize),
                data = studentDtos
            };
        }
    }
}
