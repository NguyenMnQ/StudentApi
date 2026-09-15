namespace StudentApi.Models
{
    public class ErrorResponse
    {
        public int Status { get; set; }

        public string Message { get; set; } = "";

        public object? Errors { get; set; }
    }
}
