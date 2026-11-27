using System.ComponentModel.DataAnnotations;
using StudentApi.Validators;

namespace StudentApi.DTO_DataTransferObject
{
    public class StudentCreateDto
    {
        //[Required]
        //[StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = "";

        //[Range(0, 10)]
        public double Score { get; set; }

        public int ClassId { get; set; }
    }
}
