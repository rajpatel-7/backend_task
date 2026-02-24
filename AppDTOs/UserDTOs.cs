using System;

namespace backend_task.AppDTOs
{
    public class CreateUserDto
    {
        public string Name { get; set; } = string.Empty;
                     public string Email { get; set; } = string.Empty;
      
  public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "USER"; 
    }

    public class UserResponseDto
    {
        public int Id { get; set; }
                 public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
                  public RoleDto Role { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class RoleDto
    {
        public int Id { get; set; }
                 public string Name { get; set; } = string.Empty;
    }
}
