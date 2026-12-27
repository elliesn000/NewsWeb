using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NewsWeb.Api.Models;
using NewsWeb.Api.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace NewsWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService, IConfiguration configuration, NewsDbContext context) : ControllerBase
    {
        private readonly NewsDbContext _context = context;
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetUsers()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.Role)
                .OrderByDescending(u => u.Id)
                .ToListAsync();

            return Ok(users);
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(UserInputRequest input)
        {
            try
            {
                var user = await userService.RegisterAsync(input);
                if (user == null)
                {
                    return BadRequest("Registration failed.");
                }
                return Ok(new UserDTO
                {
                    Id = user.Id,
                    Email = user.Email,
                    Username = user.Username,
                    Role = user.Role
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(UserInputRequest input)
        {
            var token = await userService.LoginAsync(input);
            if(token == null)
            {
                return BadRequest("Invalid email or password.");
            }
            return Ok(token);
        }
        
    }
}

