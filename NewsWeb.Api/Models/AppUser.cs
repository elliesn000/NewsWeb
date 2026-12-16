namespace NewsWeb.Api.Models;
public enum UserRole { ContentCreator, MarketingManager, SuperAdmin }
public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.ContentCreator;
    public List<ArticleAction> ArticleActions { get; } = [];
    public List<Article> Articles { get; } = [];

    public static AppUser Create(string username, UserRole role)
    {
        if(string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Error: Username cannot be empty.", nameof(username));
        }
        return new AppUser
        {            
            Username = username,
            Role = role
        };
    }
}




    