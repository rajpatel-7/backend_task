using System;

namespace backend_task.AppModels
{
    public class TicketStatusLog
    {
        public int Id { get; set; }
              public int TicketId { get; set; }
             public string OldStatus { get; set; } = string.Empty;
          public string NewStatus { get; set; } = string.Empty;
              public int ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

       
                  public Ticket? Ticket { get; set; }
        public User? User { get; set; }
    }
}
