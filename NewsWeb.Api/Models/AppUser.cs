namespace NewsWeb.Api.Models;
public enum UserRole { ContentCreator, MarketingManager, SuperAdmin }
public class AppUser
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string? Username { get; set; }
    public UserRole Role { get; set; } = UserRole.ContentCreator;
    public List<Article> Articles { get; } = [];

    public static AppUser Create(string email, string password, string? username, UserRole role)
    {
        if(string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Error: Email cannot be empty.", nameof(email));
        }
        return new AppUser
        {
            Email = email,
            Password = password,
            Username = username,
            Role = role
        };
    }
}




    