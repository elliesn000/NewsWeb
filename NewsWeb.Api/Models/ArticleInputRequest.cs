namespace NewsWeb.Api.Models;
public class ArticleInputRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
}