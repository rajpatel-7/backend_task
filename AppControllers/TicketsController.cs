using backend_task.AppData;
using backend_task.AppDTOs;
using backend_task.AppModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace backend_task.AppControllers
{
    [ApiController]
    [Route("tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
                     var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);


            return int.TryParse(userIdStr, out int id) ? id : 0;
        }

        private string GetCurrentUserRole()
        {
              return User.FindFirstValue(ClaimTypes.Role) ?? "USER";
        }

        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
        {
              if (!ModelState.IsValid) return BadRequest(ModelState);

            var ticket = new Ticket
            {
                             Title = dto.Title,
                Description = dto.Description,
                 Priority = dto.Priority.ToUpper(),
                  Status = "OPEN",
                 CreatedBy = GetCurrentUserId()
            };


                    _context.Tickets.Add(ticket);
             await _context.SaveChangesAsync();



            // Fetch to return created info
            var savedTicket = await _context.Tickets
                     .Include(t => t.Creator).ThenInclude(u => u!.Role)

                 .FirstAsync(t => t.Id == ticket.Id);

             return CreatedAtAction(nameof(GetTickets), new { id = ticket.Id }, MapToResponse(savedTicket));
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
                      var userId = GetCurrentUserId();
                var role = GetCurrentUserRole();

            var query = _context.Tickets
                     .Include(t => t.Creator).ThenInclude(u => u!.Role)



                .Include(t => t.Assignee).ThenInclude(u => u!.Role)
                        .AsQueryable();

            if (role == "USER")
            {
                    query = query.Where(t => t.CreatedBy == userId);



            }
            else if (role == "SUPPORT")
            {
                query = query.Where(t => t.AssignedTo == userId);


            }
            // MANAGER sees all

            var tickets = await query.ToListAsync();

                
                 return Ok(tickets.Select(MapToResponse));
        }

        [HttpPatch("{id}/assign")]


        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketDto dto)
        {
            var ticket = await _context.Tickets
                  .Include(t => t.Creator).ThenInclude(u => u!.Role)
                  .Include(t => t.Assignee).ThenInclude(u => u!.Role)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

                    var userToAssign = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == dto.UserId);



            if (userToAssign == null) return BadRequest("User not found.");
            
            if (userToAssign.Role?.Name == "USER")
                return BadRequest("Cannot assign tickets to a USER role.");



                      ticket.AssignedTo = dto.UserId;
            await _context.SaveChangesAsync();
    
                        ticket.Assignee = userToAssign; // Update object for response mapping
            return Ok(MapToResponse(ticket));
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "MANAGER,SUPPORT")]


        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusDto dto)
        {
                var ticket = await _context.Tickets
                             .Include(t => t.Creator).ThenInclude(u => u!.Role)
                .Include(t => t.Assignee).ThenInclude(u => u!.Role)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

                      string newStatus = dto.Status.ToUpper();
              string oldStatus = ticket.Status;

            // Validate status transitions
            bool isValidTransition = false;
            switch(oldStatus)
            {
                             case "OPEN": if (newStatus == "IN_PROGRESS" || newStatus == "CLOSED") isValidTransition = true; break;


                 case "IN_PROGRESS": if (newStatus == "RESOLVED" || newStatus == "CLOSED") isValidTransition = true; break;


                     case "RESOLVED": if (newStatus == "CLOSED") isValidTransition = true; break;
            }

            if (!isValidTransition && newStatus != oldStatus) 
            {
                                 return BadRequest($"Invalid status transition from {oldStatus} to {newStatus}. Rules: OPEN -> IN_PROGRESS -> RESOLVED -> CLOSED.");
            }

            if (newStatus != oldStatus)
            {
                ticket.Status = newStatus;

              
                var log = new TicketStatusLog
                {
                    TicketId = ticket.Id,
                                OldStatus = oldStatus,
                        NewStatus = newStatus,
                    ChangedBy = GetCurrentUserId()



                };
                _context.TicketStatusLogs.Add(log);






                await _context.SaveChangesAsync();
            }

            return Ok(MapToResponse(ticket));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);  


                     if (ticket == null) return NotFound();

            _context.Tickets.Remove(ticket);
                        await _context.SaveChangesAsync();

             return NoContent();
        }

        private static TicketResponseDto MapToResponse(Ticket t)
        {
            return new TicketResponseDto
            {       
                            Id = t.Id,
                Title = t.Title,
                            Description = t.Description,
                Status = t.Status,

                                Priority = t.Priority,
                CreatedAt = t.CreatedAt,
                            CreatedBy = t.Creator == null ? null : new UserResponseDto
                {
                    Id = t.Creator.Id,
                        Name = t.Creator.Name,
                    Email = t.Creator.Email,
                            Role = new RoleDto { Id = t.Creator.Role!.Id, Name = t.Creator.Role.Name },
                     CreatedAt = t.Creator.CreatedAt
                },
                AssignedTo = t.Assignee == null ? null : new UserResponseDto
                {
                    Id = t.Assignee.Id,
                                Name = t.Assignee.Name,
                    Email = t.Assignee.Email,
                        Role = new RoleDto { Id = t.Assignee.Role!.Id, Name = t.Assignee.Role.Name },
                    CreatedAt = t.Assignee.CreatedAt
                }
            };
        }
    }
}
