using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NewsWeb.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace NewsWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IConfiguration configuration) : ControllerBase
    {
        private readonly NewsDbContext _context;
        //public UsersController(NewsDbContext context)
        //{
        //    _context = context;
        //}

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
                if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
                {
                    return BadRequest("Email and password are required.");
                }
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(input.Password);
                var createUser = Models.User.Create(input.Email, hashedPassword, input.Username, input.Role);
                _context.Users.Add(createUser);
                await _context.SaveChangesAsync();
                return Ok(createUser);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(UserInputRequest input)
        {

            if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
            {
                return BadRequest("Email and password are required.");
            }
            var user = _context.Users.FirstOrDefault(u => u.Email == input.Email);
            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return Unauthorized("Invalid email or password.");
            }

            string token = CreateToken(user);
            return Ok(token);
        }
        private string CreateToken(User user)

        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("your_secret_key_here"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("Jwt:Issuer"),
                audience: configuration.GetValue<string>("Jwt:Audience"),
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);


        }
    }
}

