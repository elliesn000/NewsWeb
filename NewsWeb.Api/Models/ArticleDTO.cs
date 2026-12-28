namespace NewsWeb.Api.Models;
public class ArticleDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public ArticleStatus Status { get; set; }
    public int? CreatedUserId { get; set; }
    public int? PublishedUserId { get; set; }
    public static ArticleDTO FromArticle(Article article)
    {
        return new ArticleDTO
        {
            Id = article.Id,
            Title = article.Title,
            Content = article.Content,
            ImageUrl = article.ImageUrl,
            CreatedAt = article.CreatedAt,
            Status = article.Status,
            CreatedUserId = article.CreatedUserId,
            PublishedUserId = article.PublishedUserId,
        };
    }
}