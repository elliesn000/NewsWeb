namespace NewsWeb.Api.Models;

public class UserInputRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Username { get; set; }
    //public UserRole Role { get; set; } = UserRole.ContentCreator;
}
