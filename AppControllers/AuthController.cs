using backend_task.AppData;
using backend_task.AppDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend_task.AppControllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
       
        
private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
                   _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _context.Users
                .Include(u => u.Role)


                          .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null)
            {
                    return Unauthorized();
            }

            bool isPasswordValid = false;
            try
            {
                        isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password);
            }
            catch (BCrypt.Net.SaltParseException)
            {
               
          isPasswordValid = false;
            }

            if (!isPasswordValid)
            {
                                return Unauthorized();
            }

            var token = GenerateJwt(user);

                         return Ok(new AuthResponseDto { Token = token });
        }

        private string GenerateJwt(backend_task.AppModels.User user)
        {
                         var jwtSettings = _config.GetSection("JwtSettings");
            var keyStr = jwtSettings["SecretKey"];



                    if (string.IsNullOrEmpty(keyStr)) throw new ArgumentNullException("JwtSettings:SecretKey is missing");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
                         var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                
            var claims = new List<Claim>
            {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                                 new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),



                                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role?.Name ?? "USER")
            };

            var token = new JwtSecurityToken(
                            issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                         claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpiryMinutes"] ?? "120")),



                        signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
