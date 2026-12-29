using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsWeb.Api.Models;
using NewsWeb.Api.Services;
namespace NewsWeb.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(IUserService userService, NewsDbContext context) : ControllerBase
{
    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<ActionResult<List<UserDTO>>> GetUsers()
    {
        var users = await context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.Role)
            .ThenByDescending(u => u.Id)
            .Select(u => UserDTO.FromUser(u))
            .ToListAsync();

        return Ok(users);
    }

    [Authorize(Roles = "SuperAdmin")]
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

            return Ok(UserDTO.FromUser(user));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(UserInputRequest input)
    {
        var token = await userService.LoginAsync(input);
        if (token == null)
        {
            return BadRequest("Invalid email or password.");
        }
        return Ok(new { token });
    }
}