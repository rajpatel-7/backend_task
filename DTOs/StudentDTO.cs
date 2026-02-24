using System.ComponentModel.DataAnnotations;

namespace backend_task.DTOs
{
    public class StudentCreateDTO
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Mobile { get; set; }

        public int CourseId { get; set; }
    }

    public class StudentUpdateDTO
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Mobile { get; set; }
        
        public int CourseId { get; set; }
    }

    public class StudentResponseDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public int CourseId { get; set; }
        // Depending on requirements, could include CourseName here
    }
}
