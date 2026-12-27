using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NewsWeb.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace NewsWeb.Api.Services;
public class UserService(IConfiguration configuration, NewsDbContext context) : IUserService
{
    private readonly NewsDbContext _context = context;
    public async Task<string?> LoginAsync(UserInputRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
        {
            throw new ArgumentException("Email and password are required");            
        }
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == input.Email);
        if (user == null)
        {
            throw new ArgumentException("Invalid email or password");         
        }

        if(new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        {
            throw new ArgumentException("Invalid email or password");
        }

        string token = CreateToken(user);
        return token;

    }

    public async Task<User?> RegisterAsync(UserInputRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
        {
            throw new ArgumentException("Email and password are required");
        }
        if (await _context.Users.AnyAsync(u => u.Email == input.Email))
        {
            throw new ArgumentException("Email already exists");
        }
        
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(input.Password);
        var createUser = User.Create(input.Email, hashedPassword, input.Username, input.Role);

        _context.Users.Add(createUser);
        await _context.SaveChangesAsync();

        return createUser;
    }


    private string CreateToken(User user)
    {
        var claims = new List<Claim>
            {
                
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
