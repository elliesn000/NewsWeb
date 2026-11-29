namespace NewsWeb.Api.Models;
public enum UserRole { None, Writer, Publisher, Admin }
public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.None;
    public List<ArticleAction> ArticleActions { get; } = [];
    public List<Article> Articles { get; } = [];

    public static AppUser Create(string username, UserRole role)
    {
        return new AppUser
        {            
            Username = username,
            Role = role
        };
    }
}




    