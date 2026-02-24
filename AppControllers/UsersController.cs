using backend_task.AppData;
using backend_task.AppDTOs;
using backend_task.AppModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend_task.AppControllers
{
    [ApiController]
    [Route("users")]
    [Authorize(Roles = "MANAGER")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [AllowAnonymous]



        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                            return BadRequest("Email already exists.");
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role.ToUpper());
            if (role == null)
            {
                return BadRequest("Invalid role.");
            }



                
            var user = new User
            {
                    Name = dto.Name,
                Email = dto.Email,


                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),

                RoleId = role.Id,


                Role = role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var responseDto = new UserResponseDto
            {
                Id = user.Id,
                        Name = user.Name,
                Email = user.Email,
                     Role = new RoleDto { Id = role.Id, Name = role.Name },
                CreatedAt = user.CreatedAt
            };

            return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, responseDto);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                              Name = u.Name,


                    Email = u.Email,
                     Role = new RoleDto { Id = u.Role!.Id, Name = u.Role.Name },


                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}
