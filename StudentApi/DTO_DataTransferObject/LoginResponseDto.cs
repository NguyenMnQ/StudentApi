namespace StudentApi.DTO_DataTransferObject
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = "";

        public string RefreshToken { get; set; } = "";
    }
}
