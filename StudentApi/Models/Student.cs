using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = "";
        public double Score { get; set; }
        public int ClassId { get; set; }
        public Class? Class { get; set; }
    }
}