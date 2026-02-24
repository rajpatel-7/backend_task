using System.ComponentModel.DataAnnotations;

namespace backend_task.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Password { get; set; } = string.Empty;

        public string? ProfileImg { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
