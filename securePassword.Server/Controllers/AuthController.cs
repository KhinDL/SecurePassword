using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using securePassword.Server.Data;
using securePassword.Server.Models;

namespace securePassword.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("User not found. go f your");

            // ⚠️ Replace this with hashed password checking in production!
            if (user.PasswordHash != dto.Password)
                return Unauthorized("Invalid password.");

            return Ok(new
            {
                user.Id,
                user.Email,
                user.Name
            });
        }
    }
}
