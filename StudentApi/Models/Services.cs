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
        Task<StudentResponseDto?> GetResponseByIdAsync(int id);
        Task<object> GetPagedByScoreAsync(double minScore, int page, int pageSize);
    }
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;
        private readonly IClassRepository _classRepository;
        public StudentService(IStudentRepository studentRepository, IMapper mapper, IClassRepository classRepository)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
            _classRepository = classRepository;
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
        public async Task<StudentResponseDto?> GetResponseByIdAsync(int id)
        {
            return await _studentRepository.GetResponseByIdAsync(id);
        }
        public async Task<StudentResponseDto> AddAsync(StudentCreateDto dto)
        {
            var classExists = await _classRepository.ExistsAsync(dto.ClassId);

            if (!classExists)
            {
                throw new ArgumentException(
                    $"Class với ID {dto.ClassId} không tồn tại.",
                    nameof(dto.ClassId));
            }
            var student = _mapper.Map<Student>(dto);

            await _studentRepository.AddAsync(student);

            await _studentRepository.SaveChangeAsync();

            return _mapper.Map<StudentResponseDto>(student);
        }

        public async Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _studentRepository.GetByIdForUpdateAsync(id);

            if (student == null)
            {
                return null;
            }

            var classExists = await _classRepository.ExistsAsync(dto.ClassId);

            if (!classExists)
            {
                throw new ArgumentException(
                    $"Class với ID {dto.ClassId} không tồn tại.",
                    nameof(dto.ClassId));
            }

            _mapper.Map(dto, student);

            await _studentRepository.UpdateAsync(student);

            await _studentRepository.SaveChangeAsync();

            var updatedStudent = await _studentRepository.GetByIdAsync(id);

            if (updatedStudent == null)
            {
                return null;
            }

            return _mapper.Map<StudentResponseDto>(updatedStudent);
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
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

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
        public async Task<object> GetPagedByScoreAsync(double minScore, int page, int pageSize)
        {
            if (minScore < 0)
                throw new ArgumentOutOfRangeException(nameof(minScore));

            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

            var students = await _studentRepository
                .GetPagedByScoreAsync(minScore, page, pageSize);

            var totalStudents = await _studentRepository
                .CountByScoreAsync(minScore);

            var studentDtos = _mapper.Map<List<StudentResponseDto>>(students);

            return new
            {
                minScore,
                page,
                pageSize,
                totalStudents = totalStudents,
                totalPages = (int)Math.Ceiling(
                    (double)totalStudents / pageSize),
                data = studentDtos
            };
        }
    }
}
