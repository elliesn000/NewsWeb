using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NewsWeb.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NewsWeb.Api.Services;

public class UserService(NewsDbContext context, IConfiguration configuration) : IUserService
{
    public async Task<User?> RegisterAsync(UserInputRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
        {
            throw new ArgumentException("Email and Password are required");
        }

        var email = input.Email.Trim();

        if (await context.Users.AnyAsync(u => u.Email == email))
        {
            throw new ArgumentException("email already exists");
        }

        var user = new User
        {
            Email = email,
            Username = input.Username,
            //Role = input.Role
        };

        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, input.Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public async Task<string?> LoginAsync(UserInputRequest input)
    {
        var email = input.Email.Trim();
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null)
        {
            return null;
        }

        var verifyResult = new PasswordHasher<User>()
            .VerifyHashedPassword(user, user.PasswordHash, input.Password);

        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateToken(user);
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Username ?? user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["AppSettings:Token"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: configuration["AppSettings:Issuer"],
            audience: configuration["AppSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}