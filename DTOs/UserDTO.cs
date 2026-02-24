using System.ComponentModel.DataAnnotations;

namespace backend_task.DTOs
{
    public class UserRegisterDTO
    {
        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Password { get; set; } = string.Empty;

        public string? ProfileImg { get; set; }
    }

    public class UserLoginDTO
    {
        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Password { get; set; } = string.Empty;
    }

    public class UserResponseDTO
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? ProfileImg { get; set; }
        public bool IsActive { get; set; }
    }
}
