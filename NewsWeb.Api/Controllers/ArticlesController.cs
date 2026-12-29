using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsWeb.Api.Models;
using System.Security.Claims;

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

    private int? GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out var userId) ? userId : null;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<ArticleDTO>>> GetPublicArticles()
    {
        var articles = await _context.Articles
            .AsNoTracking()
            .Where(a => a.Status == ArticleStatus.Published)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => ArticleDTO.FromArticle(a))
            .ToListAsync();
        return Ok(articles);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<ArticleDTO>> GetArticleById(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null || article.Status == ArticleStatus.Deleted)
        {
            return NotFound();
        }

        return Ok(ArticleDTO.FromArticle(article));
    }


    //authorized endpoints for content creators, marketing managers, and super admins------

    [Authorize(Roles = "ContentCreator,MarketingManager,SuperAdmin")]
    [HttpGet("admin")]
    public async Task<ActionResult<List<ArticleDTO>>> GetArticles()
    {
        var articles = await _context.Articles
            .AsNoTracking()
            .Where(a => a.Status != ArticleStatus.Deleted)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => ArticleDTO.FromArticle(a))
            .ToListAsync();
        return Ok(articles);
    }


    [Authorize(Roles = "ContentCreator,SuperAdmin")]
    [HttpPost("admin/create")]
    public async Task<ActionResult<ArticleDTO>> CreateArticle(ArticleInputRequest input)
    {
        try
        {
            var article = Article.Create(input.Title, input.Content, input.ImageUrl, GetCurrentUserId());

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetArticleById), new { id = article.Id }, ArticleDTO.FromArticle(article));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [Authorize(Roles = "ContentCreator,SuperAdmin")]
    [HttpPut("admin/{id}/edit")]
    public async Task<ActionResult<ArticleDTO>> UpdateArticle(int id, [FromBody] ArticleInputRequest input)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null || article.Status == ArticleStatus.Deleted)
            {
                return NotFound();
            }
            if (article.Status == ArticleStatus.Published)
            {
                return BadRequest(new { error = "Published article cannot be edited." });
            }

            article.Update(input.Title, input.Content, input.ImageUrl);
            await _context.SaveChangesAsync();
            return Ok(ArticleDTO.FromArticle(article));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [Authorize(Roles = "MarketingManager,SuperAdmin")]
    [HttpPatch("admin/{id}/status")]
    public async Task<ActionResult<ArticleDTO>> ChangeArticleStatus(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null || article.Status == ArticleStatus.Deleted)
        {
            return NotFound();
        }
        if (article.Status == ArticleStatus.Published)
        {
            return BadRequest(new { error = "Published article cannot return to Draft." });
        }

        article.UpdateStatus(ArticleStatus.Published, GetCurrentUserId());
        await _context.SaveChangesAsync();
        return Ok(ArticleDTO.FromArticle(article));
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPatch("admin/{id}/softDelete")]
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

    ////delete - waiting - now the deleted articles not shown in the list of articles, so we can just keep them in the database for now.
    //[Authorize(Roles = "SuperAdmin")]
    //[HttpDelete("{id}")]
    //public async Task<ActionResult> DeleteArticle(int id)
    //{
    //    var article = await _context.Articles.FindAsync(id);
    //    if (article == null || article.Status != ArticleStatus.Deleted)
    //    {
    //        return NotFound();
    //    }

    //    _context.Articles.Remove(article);
    //    await _context.SaveChangesAsync();
    //    return NoContent();
    //}
}
