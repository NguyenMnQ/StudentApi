using AutoMapper;
using Moq;
using StudentApi.DTO_DataTransferObject;
using StudentApi.Models;
using StudentApi.Repositories;
using StudentApi.Services;

namespace StudentApi.Tests.Services
{
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _studentRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IClassRepository> _classRepositoryMock;
        private readonly StudentService _studentService;

        public StudentServiceTests()
        {
            _studentRepositoryMock = new Mock<IStudentRepository>();
            _mapperMock = new Mock<IMapper>();
            _classRepositoryMock = new Mock<IClassRepository>();

            _studentService = new StudentService(
                _studentRepositoryMock.Object,
                _mapperMock.Object,
                _classRepositoryMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_WhenStudentNotFound_ReturnsNull()
        {
            _studentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(999))
                .ReturnsAsync((Student?)null);

            var result = await _studentService.GetByIdAsync(999);

            Assert.Null(result);

            _studentRepositoryMock.Verify(
                repo => repo.GetByIdAsync(999),
                Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsMappedStudentResponseDto()
        {
            int studentId = 1;

            var student = new Student
            {
                Id = studentId,
                Name = "Minh",
                Score = 8.5
            };

            var expectedDto = new StudentResponseDto
            {
                Id = studentId,
                Name = "Minh",
                Score = 8.5
            };

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(studentId))
                .ReturnsAsync(student);

            _mapperMock
                .Setup(mapper => mapper.Map<StudentResponseDto>(student))
                .Returns(expectedDto);

            var result = await _studentService.GetByIdAsync(studentId);

            Assert.NotNull(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.Name, result.Name);
            Assert.Equal(expectedDto.Score, result.Score);

            _studentRepositoryMock.Verify(
                repo => repo.GetByIdAsync(studentId),
                Times.Once);
        }

        [Fact]
        public async Task AddAsync_WhenClassNotFound_ThrowsArgumentException()
        {
            // Arrange
            var dto = new StudentCreateDto
            {
                Name = "Minh",
                Score = 8.5,
                ClassId = 999
            };

            _classRepositoryMock
                .Setup(repo => repo.ExistsAsync(999))
                .ReturnsAsync(false);

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _studentService.AddAsync(dto));

            // Assert
            Assert.Equal("ClassId", exception.ParamName);

            _studentRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Student>()),
                Times.Never);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Never);
        }

        [Fact]
        public async Task AddAsync_WhenClassExists_ReturnsStudentResponseDto()
        {
            // Arrange
            var dto = new StudentCreateDto
            {
                Name = "Minh",
                Score = 8.5,
                ClassId = 1
            };

            var student = new Student
            {
                Id = 10,
                Name = "Minh",
                Score = 8.5,
                ClassId = 1
            };

            var expectedDto = new StudentResponseDto
            {
                Id = 10,
                Name = "Minh",
                Score = 8.5
            };

            _classRepositoryMock
                .Setup(repo => repo.ExistsAsync(1))
                .ReturnsAsync(true);

            _mapperMock
                .Setup(mapper => mapper.Map<Student>(dto))
                .Returns(student);

            _mapperMock
                .Setup(mapper => mapper.Map<StudentResponseDto>(student))
                .Returns(expectedDto);

            // Act
            var result = await _studentService.AddAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.Name, result.Name);
            Assert.Equal(expectedDto.Score, result.Score);

            _studentRepositoryMock.Verify(
                repo => repo.AddAsync(student),
                Times.Once);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WhenStudentNotFound_ReturnsNull()
        {
            // Arrange
            int studentId = 999;

            var dto = new StudentUpdateDto
            {
                Name = "Minh Updated",
                Score = 9.0,
                ClassId = 1
            };

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdForUpdateAsync(studentId))
                .ReturnsAsync((Student?)null);

            // Act
            var result = await _studentService.UpdateAsync(studentId, dto);

            // Assert
            Assert.Null(result);

            _studentRepositoryMock.Verify(
                repo => repo.GetByIdForUpdateAsync(studentId),
                Times.Once);

            _classRepositoryMock.Verify(
                repo => repo.ExistsAsync(It.IsAny<int>()),
                Times.Never);

            _studentRepositoryMock.Verify(
                repo => repo.UpdateAsync(It.IsAny<Student>()),
                Times.Never);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_WhenClassNotFound_ThrowsArgumentException()
        {
            // Arrange
            int studentId = 1;

            var student = new Student
            {
                Id = studentId,
                Name = "Minh",
                Score = 8.5,
                ClassId = 1
            };

            var dto = new StudentUpdateDto
            {
                Name = "Minh Updated",
                Score = 9.0,
                ClassId = 999
            };

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdForUpdateAsync(studentId))
                .ReturnsAsync(student);

            _classRepositoryMock
                .Setup(repo => repo.ExistsAsync(999))
                .ReturnsAsync(false);

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _studentService.UpdateAsync(studentId, dto));

            // Assert
            Assert.Equal("ClassId", exception.ParamName);

            _studentRepositoryMock.Verify(
                repo => repo.UpdateAsync(It.IsAny<Student>()),
                Times.Never);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Never);
        }


        [Fact]
        public async Task UpdateAsync_WhenStudentAndClassExist_ReturnsUpdatedStudentDto()
        {
            // Arrange
            int studentId = 1;

            var student = new Student
            {
                Id = studentId,
                Name = "Minh",
                Score = 8.5,
                ClassId = 1
            };

            var dto = new StudentUpdateDto
            {
                Name = "Minh Updated",
                Score = 9.0,
                ClassId = 2
            };

            var updatedStudent = new Student
            {
                Id = studentId,
                Name = "Minh Updated",
                Score = 9.0,
                ClassId = 2
            };

            var expectedDto = new StudentResponseDto
            {
                Id = studentId,
                Name = "Minh Updated",
                Score = 9.0
            };

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdForUpdateAsync(studentId))
                .ReturnsAsync(student);

            _classRepositoryMock
                .Setup(repo => repo.ExistsAsync(2))
                .ReturnsAsync(true);

            _mapperMock
                .Setup(mapper => mapper.Map(dto, student))
                .Callback<StudentUpdateDto, Student>((source, destination) =>
                {
                    destination.Name = source.Name;
                    destination.Score = source.Score;
                    destination.ClassId = source.ClassId;
                });

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(studentId))
                .ReturnsAsync(updatedStudent);

            _mapperMock
                .Setup(mapper => mapper.Map<StudentResponseDto>(updatedStudent))
                .Returns(expectedDto);

            // Act
            var result = await _studentService.UpdateAsync(studentId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.Name, result.Name);
            Assert.Equal(expectedDto.Score, result.Score);

            _studentRepositoryMock.Verify(
                repo => repo.UpdateAsync(student),
                Times.Once);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenStudentNotFound_ReturnsFalse()
        {
            // Arrange
            int studentId = 999;

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(studentId))
                .ReturnsAsync((Student?)null);

            // Act
            var result = await _studentService.DeleteAsync(studentId);

            // Assert
            Assert.False(result);

            _studentRepositoryMock.Verify(
                repo => repo.GetByIdAsync(studentId),
                Times.Once);

            _studentRepositoryMock.Verify(
                repo => repo.DeleteAsync(It.IsAny<Student>()),
                Times.Never);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Never);
        }
        [Fact]
        public async Task DeleteAsync_WhenStudentExists_ReturnsTrue()
        {
            // Arrange
            int studentId = 1;

            var student = new Student
            {
                Id = studentId,
                Name = "Minh",
                Score = 8.5,
                ClassId = 1
            };

            _studentRepositoryMock
                .Setup(repo => repo.GetByIdAsync(studentId))
                .ReturnsAsync(student);

            // Act
            var result = await _studentService.DeleteAsync(studentId);

            // Assert
            Assert.True(result);

            _studentRepositoryMock.Verify(
                repo => repo.GetByIdAsync(studentId),
                Times.Once);

            _studentRepositoryMock.Verify(
                repo => repo.DeleteAsync(student),
                Times.Once);

            _studentRepositoryMock.Verify(
                repo => repo.SaveChangeAsync(),
                Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMappedStudentList()
        {
            // Arrange
            var students = new List<Student>
    {
        new Student
        {
            Id = 1,
            Name = "Minh",
            Score = 8.5
        },
        new Student
        {
            Id = 2,
            Name = "Quan",
            Score = 9.0
        }
    };

            var expectedDtos = new List<StudentResponseDto>
    {
        new StudentResponseDto
        {
            Id = 1,
            Name = "Minh",
            Score = 8.5
        },
        new StudentResponseDto
        {
            Id = 2,
            Name = "Quan",
            Score = 9.0
        }
    };

            _studentRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(students);

            _mapperMock
                .Setup(mapper => mapper.Map<List<StudentResponseDto>>(students))
                .Returns(expectedDtos);

            // Act
            var result = await _studentService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);

            Assert.Equal("Minh", result[0].Name);
            Assert.Equal("Quan", result[1].Name);

            _studentRepositoryMock.Verify(
                repo => repo.GetAllAsync(),
                Times.Once);
        }

        [Fact]
        public async Task SearchAsync_ReturnsMappedStudents()
        {
            // Arrange
            string searchName = "Minh";

            var students = new List<Student>
    {
        new Student
        {
            Id = 1,
            Name = "Minh",
            Score = 8.5
        },
        new Student
        {
            Id = 2,
            Name = "Minh Anh",
            Score = 9.0
        }
    };

            var expectedDtos = new List<StudentResponseDto>
    {
        new StudentResponseDto
        {
            Id = 1,
            Name = "Minh",
            Score = 8.5
        },
        new StudentResponseDto
        {
            Id = 2,
            Name = "Minh Anh",
            Score = 9.0
        }
    };

            _studentRepositoryMock
                .Setup(repo => repo.SearchAsync(searchName))
                .ReturnsAsync(students);

            _mapperMock
                .Setup(mapper => mapper.Map<List<StudentResponseDto>>(students))
                .Returns(expectedDtos);

            // Act
            var result = await _studentService.SearchAsync(searchName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Minh", result[0].Name);
            Assert.Equal("Minh Anh", result[1].Name);

            _studentRepositoryMock.Verify(
                repo => repo.SearchAsync(searchName),
                Times.Once);
        }

        [Fact]
        public async Task FilterByScoreAsync_ReturnsMappedStudents()
        {
            // Arrange
            double score = 8.0;

            var students = new List<Student>
    {
        new Student
        {
            Id = 1,
            Name = "Minh",
            Score = 8.5
        },
        new Student
        {
            Id = 2,
            Name = "Quan",
            Score = 9.0
        }
    };

            var expectedDtos = new List<StudentResponseDto>
    {
        new StudentResponseDto
        {
            Id = 1,
            Name = "Minh",
            Score = 8.5
        },
        new StudentResponseDto
        {
            Id = 2,
            Name = "Quan",
            Score = 9.0
        }
    };

            _studentRepositoryMock
                .Setup(repo => repo.FilterByScoreAsync(score))
                .ReturnsAsync(students);

            _mapperMock
                .Setup(mapper => mapper.Map<List<StudentResponseDto>>(students))
                .Returns(expectedDtos);

            // Act
            var result = await _studentService.FilterByScoreAsync(score);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Minh", result[0].Name);
            Assert.Equal("Quan", result[1].Name);

            _studentRepositoryMock.Verify(
                repo => repo.FilterByScoreAsync(score),
                Times.Once);
        }
    }
}
