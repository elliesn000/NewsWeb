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
    public async Task<ActionResult<List<ArticleDTO>>> GetArticles()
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
        if (article == null || article.Status == ArticleStatus.Deleted)
        {
            return NotFound();
        }
        return article;
    }

    [HttpPost]
    public async Task<ActionResult<ArticleDTO>> CreateArticle(ArticleInputRequest input)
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
    public async Task<ActionResult<ArticleDTO>> UpdateArticle(int id, [FromBody] ArticleInputRequest input)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null || article.Status == ArticleStatus.Deleted)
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


    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ArticleDTO>> ChangeArticleStatus(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null || article.Status == ArticleStatus.Deleted)
        {
            return NotFound();
        }

        var newStatus = article.Status == ArticleStatus.Draft ? ArticleStatus.Published : ArticleStatus.Draft;
        article.UpdateStatus(newStatus);
        await _context.SaveChangesAsync();
        return Ok(ArticleDTO.FromArticle(article));
    }

    [HttpPatch("{id}/softDelete")]
    public async Task<ActionResult<ArticleDTO>> SoftDeleteArticle(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null || article.Status == ArticleStatus.Deleted)
        {
            return NotFound();
        }
        article.UpdateStatus(ArticleStatus.Deleted);
        await _context.SaveChangesAsync();
        return Ok(ArticleDTO.FromArticle(article));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteArticle(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null || article.Status != ArticleStatus.Deleted)
        {
            return NotFound();
        }

        _context.Articles.Remove(article);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

