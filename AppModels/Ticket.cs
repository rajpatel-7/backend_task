using System;

namespace backend_task.AppModels
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "OPEN";
        public string Priority { get; set; } = "MEDIUM";
        
        public int CreatedBy { get; set; }
        public int? AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User? Creator { get; set; }
        public User? Assignee { get; set; }
    }
}
