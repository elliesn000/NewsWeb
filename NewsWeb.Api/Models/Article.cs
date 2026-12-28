namespace NewsWeb.Api.Models;

public enum ArticleStatus { Draft, Published, Deleted }

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public ArticleStatus Status { get; set; } = ArticleStatus.Draft;
    public int? CreatedUserId { get; set; } // Waiting for update user to be created for presentation article -> require later
    public User? CreatedUser { get; set; } // Waiting for update user to be created for presentation article -> require later
    public int? PublishedUserId { get; set; }
    public User? PublishedUser { get; set; }

    public static Article Create(string title, string? content, string? imageUrl, int? createdUserId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Error: Title cannot be empty.", nameof(title));
        }

        return new Article
        {
            Title = title,
            Content = content,
            ImageUrl = imageUrl,
            CreatedUserId = createdUserId
        };
    }

    public void Update(string title, string? content, string? imageUrl)
    {
        if (Status == ArticleStatus.Published)
        {
            throw new InvalidOperationException("Error: Published article cannot be edited.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Error: Title cannot be empty.", nameof(title));
        }

        Title = title;
        Content = content;
        ImageUrl = imageUrl;
    }

    public void UpdateStatus(ArticleStatus status, int? publishedUserId = null)
    {
        if (Status == ArticleStatus.Published && status == ArticleStatus.Draft)
        {
            throw new InvalidOperationException("Error: Published article cannot return to Draft.");
        }

        Status = status;

        if (status == ArticleStatus.Published)
        {
            PublishedUserId = publishedUserId;
        }
    }
}