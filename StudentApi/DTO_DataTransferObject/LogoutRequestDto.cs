using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTO_DataTransferObject
{
    public class LogoutRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = "";
    }
}
