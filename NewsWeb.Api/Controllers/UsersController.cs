using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;
using NewsWeb.Api.Models;

namespace NewsWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public static User user = new User();        

        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok();
        }

        [HttpPost("register")]
        public ActionResult<User> Register(UserInputRequest input)
        {
            if(string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
            {
                return BadRequest("Email and password are required.");
            }
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(input.Password);
            user.PasswordHash = hashedPassword;
            user.Email = input.Email;
            user.Role = input.Role;
            return Ok(user);
        }
    }
}
