using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTO_DataTransferObject
{
    public class StudentUpdateDto
    {
            [Required]
            [StringLength(100, MinimumLength = 2)]
            public string Name { get; set; } = "";

            [Range(0, 10)]
            public double Score { get; set; }
    }
}
