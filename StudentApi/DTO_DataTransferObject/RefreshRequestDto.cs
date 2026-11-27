using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTO_DataTransferObject
{
    public class RefreshRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = "";
    }
}
