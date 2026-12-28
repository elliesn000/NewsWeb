namespace NewsWeb.Api.Models;
public enum UserRole { ContentCreator, MarketingManager, SuperAdmin }
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Username { get; set; }
    public UserRole Role { get; set; } = UserRole.ContentCreator;
    public List<Article> CreatedArticles { get; } = [];
    public List<Article> PublishedArticles { get; } = [];

    public static User Create(string email, string password, string? username, UserRole role)
    {
        return new User
        {
            Email = email,
            PasswordHash = password,
            Username = username,
            Role = role
        };
    }
}


    