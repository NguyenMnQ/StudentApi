namespace StudentApi.DTO_DataTransferObject
{
    public class StudentResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public double Score { get; set; }

        public int ClassId { get; set; }

        public string ClassName { get; set; } = "";
    }
}
