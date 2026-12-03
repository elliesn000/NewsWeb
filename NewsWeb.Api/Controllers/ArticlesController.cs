using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsWeb.Api.Models;

namespace NewsWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly NewsDbContext _context;

    public ArticlesController(NewsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Article>>> GetArticles()
    {
        var articles = await _context.Articles
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return Ok(articles);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Article>> GetArticleById(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null)
        {
            return NotFound();
        }
        return article;
    }

    [HttpPost]
    public async Task<ActionResult<ArticleDTO>> CreateArticle(ArticleInputDTO input)
    {
        try
        {
            var article = Article.Create(input.Title, input.Content, input.ImageUrl);

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetArticleById), new { id = article.Id }, ArticleDTO.FromArticle(article));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ArticleDTO>> UpdateArticle(int id, [FromBody] ArticleInputDTO input)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return NotFound();
            }
            article.Update(input.Title, input.Content, input.ImageUrl);
            await _context.SaveChangesAsync();
            return Ok(ArticleDTO.FromArticle(article));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

