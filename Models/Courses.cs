using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_task.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Duration { get; set; }

        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Fees { get; set; }

        // Navigation Property
        public ICollection<Student>? Students { get; set; }
    }
}
