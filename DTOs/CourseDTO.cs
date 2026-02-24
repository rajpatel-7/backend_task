using System.ComponentModel.DataAnnotations;

namespace backend_task.DTOs
{
    public class CourseCreateDTO
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Duration { get; set; }

        [Range(0, 999999.99)]
        public decimal Fees { get; set; }
    }

    public class CourseUpdateDTO
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Duration { get; set; }

        [Range(0, 999999.99)]
        public decimal Fees { get; set; }
    }

    public class CourseResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Duration { get; set; }
        public decimal Fees { get; set; }
    }
}
