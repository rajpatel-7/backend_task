using System;
using System.ComponentModel.DataAnnotations;

namespace backend_task.AppDTOs
{
    public class CreateTicketDto
    {
        [Required]
             [MinLength(5, ErrorMessage = "Title must be at least 5 characters.")]
                public string Title { get; set; } = string.Empty;

        [Required]
                     [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
                 public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = "LOW";
    }

    public class TicketResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
                public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;
        
        public UserResponseDto? CreatedBy { get; set; }


                public UserResponseDto? AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; }

    }

    public class AssignTicketDto
    {
        [Required]
             public int UserId { get; set; }
    }

    public class UpdateTicketStatusDto
    {
        [Required]
             public string Status { get; set; } = string.Empty; 
    }
}
