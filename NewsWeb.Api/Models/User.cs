namespace NewsWeb.Api.Models;
public enum UserRole { ContentCreator, MarketingManager, SuperAdmin }
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Username { get; set; }
    public UserRole Role { get; set; } = UserRole.ContentCreator;
    public List<Article> Articles { get; } = [];

    public static User Create(string email, string password, string? username, UserRole role)
    {
        if(string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Error: Email cannot be empty.", nameof(email));
        }
        return new User
        {
            Email = email,
            PasswordHash = password,
            Username = username,
            Role = role
        };
    }
}




    