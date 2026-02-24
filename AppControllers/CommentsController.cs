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
    [Authorize]
    public class CommentsController : ControllerBase
    {
          private readonly AppDbContext _context;
            
        public CommentsController(AppDbContext context)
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

        private async Task<bool> CanAccessTicket(Ticket ticket)
        {
            var role = GetCurrentUserRole();



                         var userId = GetCurrentUserId();

            if (role == "MANAGER") return true;


                      if (role == "SUPPORT" && ticket.AssignedTo == userId) return true;


            if (role == "USER" && ticket.CreatedBy == userId) return true;
            
            return false;
        }

        [HttpPost("tickets/{id}/comments")]
        public async Task<IActionResult> AddComment(int id, [FromBody] CreateCommentDto dto)
        {
                  if (!ModelState.IsValid) return BadRequest(ModelState);

              var ticket = await _context.Tickets.FindAsync(id);




                     if (ticket == null) return NotFound("Ticket not found.");

             if (!await CanAccessTicket(ticket)) return Forbid();



            var comment = new TicketComment
            {
                      TicketId = id,
                UserId = GetCurrentUserId(),
                       Comment = dto.Comment
            };

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();


            var savedComment = await _context.TicketComments
                         .Include(c => c.User).ThenInclude(u => u!.Role)
                .FirstAsync(c => c.Id == comment.Id);



            return CreatedAtAction(nameof(AddComment), new { id = comment.Id }, MapToResponse(savedComment));
        }

        [HttpGet("tickets/{id}/comments")]
        public async Task<IActionResult> GetComments(int id)
        {                       
                         var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound("Ticket not found.");



            if (!await CanAccessTicket(ticket)) return Forbid();

            var comments = await _context.TicketComments
                                     .Include(c => c.User).ThenInclude(u => u!.Role)


                .Where(c => c.TicketId == id)
                .ToListAsync();

            return Ok(comments.Select(MapToResponse));
        }

        [HttpPatch("comments/{id}")]
        public async Task<IActionResult> EditComment(int id, [FromBody] UpdateCommentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

                       var comment = await _context.TicketComments.FindAsync(id);
            if (comment == null) return NotFound();

                var userId = GetCurrentUserId();



            var role = GetCurrentUserRole();


            if (role != "MANAGER" && comment.UserId != userId)
            {
                return Forbid();
            }

            comment.Comment = dto.Comment;


            await _context.SaveChangesAsync();

                                  var savedComment = await _context.TicketComments
                .Include(c => c.User).ThenInclude(u => u!.Role)
                .FirstOrDefaultAsync(c => c.Id == id);

            return Ok(MapToResponse(savedComment!));
        }

        [HttpDelete("comments/{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
                          var comment = await _context.TicketComments.FindAsync(id);


             if (comment == null) return NotFound();

            var userId = GetCurrentUserId();


                var role = GetCurrentUserRole();

            if (role != "MANAGER" && comment.UserId != userId)
            {
                return Forbid();
            }

            _context.TicketComments.Remove(comment);


                  await _context.SaveChangesAsync();

            return NoContent();
        }

        private static CommentResponseDto MapToResponse(TicketComment c)
        {
            return new CommentResponseDto
            {
                 Id = c.Id,
                    Comment = c.Comment,
                    CreatedAt = c.CreatedAt,


                         User = c.User == null ? null : new UserResponseDto
                {
                        Id = c.User.Id,
                       Name = c.User.Name,


                    Email = c.User.Email,

                         Role = new RoleDto { Id = c.User.Role!.Id, Name = c.User.Role.Name },


                    CreatedAt = c.User.CreatedAt
                }
            };
        }
    }
}
