using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.DTO_DataTransferObject;
using StudentApi.Services;
using Microsoft.AspNetCore.Authorization;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentController> _logger;

        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }
        //private readonly IStudentService _studentService;

        //public StudentController(IStudentService studentService)
        //{
        //    _studentService = studentService;
        //}


        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            _logger.LogInformation("Getting all students");

            var students = await _studentService.GetAllAsync();

            _logger.LogInformation("Found {Count} students",students.Count);

            return Ok(students);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            _logger.LogInformation("Getting student with ID {Id}",id);

            StudentResponseDto? student = await _studentService.GetResponseByIdAsync(id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} was not found",id);

                return NotFound(new ErrorResponse
                {
                    Status = 404,
                    Message = "Không tìm thấy Student."
                });
            }

            return Ok(student);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddStudent(StudentCreateDto dto)
        {
            _logger.LogInformation("Creating student {Name}",dto.Name);

            StudentResponseDto newStudent = await _studentService.AddAsync(dto);

            _logger.LogInformation("Created student with ID {Id}",newStudent.Id);

            return CreatedAtAction(nameof(GetStudentById),new { id = newStudent.Id },newStudent);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto dto)
        {
            var student = await _studentService.UpdateAsync(id, dto);

            if (student == null)
            {
                return NotFound(new ErrorResponse
                {
                    Status = 404,
                    Message = "Không tìm thấy Student."
                });
            }

            return Ok(student);
        }


        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ErrorResponse
                {
                    Status = 404,
                    Message = "Không tìm thấy Student."
                });
            }

            return NoContent();
        }

        //GET HS THEO SCORE
        [HttpGet("score/{score}")]
        public async Task<IActionResult> GetStudentByScore(double score)
        {
            var student = await _studentService.FilterByScoreAsync(score);

            return Ok(student);
        }

        [HttpGet("sort")]
        public async Task<IActionResult> SortByScore()
        {
            var students = await _studentService.SortByScoreAsync();

            return Ok(students);
        }

        [HttpGet("name")]
        public async Task<IActionResult> GetStudentByName(string name)
        {
            var student = await _studentService.SearchAsync(name);

            return Ok(student);
        }

        //Phan trang - Pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetStudentsPaged(int page = 1,int pageSize = 3)
        {
            if (page < 1 || pageSize < 1)
            {
                return BadRequest(new ErrorResponse
                {
                    Status = 400,
                    Message = "Dữ liệu không hợp lệ.",
                    Errors = new
                    {
                        Page = "Page phải lớn hơn 0.",
                        PageSize = "PageSize phải lớn hơn 0."
                    }
                });
            }

            var result = await _studentService.GetPagedAsync(page, pageSize);

            return Ok(result);
        }
        [HttpGet("paged-by-score")]
        public async Task<IActionResult> GetStudentsPagedByScore(double minScore = 8, int page = 1, int pageSize = 3)
        {
            if (minScore < 0 || page < 1 || pageSize < 1)
            {
                return BadRequest(new ErrorResponse
                {
                    Status = 400,
                    Message = "Dữ liệu không hợp lệ.",
                    Errors = new
                    {
                        MinScore = "MinScore phải lớn hơn hoặc bằng 0.",
                        Page = "Page phải lớn hơn 0.",
                        PageSize = "PageSize phải lớn hơn 0."
                    }
                });
            }

            var result = await _studentService.GetPagedByScoreAsync(
                minScore, page, pageSize);

            return Ok(result);
        }
    }
}
// Feature: Student Search