using System;
using System.ComponentModel.DataAnnotations;

namespace backend_task.AppDTOs
{
    public class CreateCommentDto
    {
        [Required]
        public string Comment { get; set; } = string.Empty;
    }

    public class UpdateCommentDto
    {
        [Required]
        public string Comment { get; set; } = string.Empty;
    }

    public class CommentResponseDto
    {
        public int Id { get; set; }
              public string Comment { get; set; } = string.Empty;
                  public UserResponseDto? User { get; set; }
             public DateTime CreatedAt { get; set; }
    }
}
