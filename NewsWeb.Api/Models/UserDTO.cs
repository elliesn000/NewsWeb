namespace NewsWeb.Api.Models;

public class UserDTO
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Username { get; set; }
    public UserRole Role { get; set; } = UserRole.ContentCreator;
    public static UserDTO FromUser(User user)
    {
        return new UserDTO
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            Role = user.Role
        };
    }
}
