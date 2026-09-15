using StudentApi.Models;

namespace StudentApi.DTO_DataTransferObject
{
    public class StudentPagedResult
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public int TotalPages { get; set; }

        public List<Student> Data { get; set; } = new();
    }
}