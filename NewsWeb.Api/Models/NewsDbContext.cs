using Microsoft.EntityFrameworkCore;

namespace NewsWeb.Api.Models;

public class NewsDbContext : DbContext
{
    public NewsDbContext(DbContextOptions<NewsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>()
            .HasOne(a => a.CreatedUser)
            .WithMany( u => u.CreatedArticles)
            .HasForeignKey(a => a.CreatedUserId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false); //waiting for update user to be created for presentation article.


        modelBuilder.Entity<Article>()
            .HasOne(a => a.PublishedUser)
            .WithMany( u => u.PublishedArticles)
            .HasForeignKey(a => a.PublishedUserId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);
    }
}






    //seed data-----------------------------
    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    optionsBuilder
    //    .UseAsyncSeeding(async (context, _, cancellationToken) =>
    //    {
    //        if (!await context.Set<User>().AnyAsync(cancellationToken))
    //        {
    //            var users = new[]
    //            {
    //                User.Create ("contenttest1@example.com", "Password123!", "contentcreator1", UserRole.ContentCreator),
    //                User.Create ("marketingtest1@example.com", "Password123!", "marketingmanager1", UserRole.MarketingManager),
    //                User.Create ("supertest1@example.com", "Password123!", "superadmin1", UserRole.SuperAdmin),
    //            };
    //            await context.Set<User>().AddRangeAsync(users, cancellationToken);
    //            await context.SaveChangesAsync(cancellationToken);
    //        }

    //        if (!await context.Set<Article>().AnyAsync(cancellationToken))
    //        {
    //            var articles = new[]
    //            {
    //                Article.Create ("Article test 1", "Content of Article 1", "https://example.com/image1.jpg"),
    //                Article.Create ("Article test 2", "Content of Article 2", "https://example.com/image2.jpg"),
    //                Article.Create ("Article test 3", "Content of Article 3", "https://example.com/image3.jpg"),
    //            };
    //            await context.Set<Article>().AddRangeAsync(articles, cancellationToken);
    //            await context.SaveChangesAsync(cancellationToken);
    //        }

    //    })


    //    .UseSeeding((context, _) =>
    //    {
    //        if (!context.Set<User>().Any())
    //        {
    //            var users = new[]
    //            {
    //                User.Create ("contenttest1@example.com", "Password123!", "contentcreator1", UserRole.ContentCreator),
    //                User.Create ("marketingtest1@example.com", "Password123!", "marketingmanager1", UserRole.MarketingManager),
    //                User.Create ("supertest1@example.com", "Password123!", "superadmin1", UserRole.SuperAdmin),
    //            };
    //            context.Set<User>().AddRange(users);
    //            context.SaveChanges();
    //        }
    //        if (!context.Set<Article>().Any())
    //        {
    //            var articles = new[]
    //            {
    //                Article.Create ("Article test 1", "Content of Article 1", "https://example.com/image1.jpg"),
    //                Article.Create ("Article test 2", "Content of Article 2", "https://example.com/image2.jpg"),
    //                Article.Create ("Article test 3", "Content of Article 3", "https://example.com/image3.jpg"),
    //            };
    //            context.Set<Article>().AddRange(articles);
    //            context.SaveChanges();
    //        }
    //    });
    //}

