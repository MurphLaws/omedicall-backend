using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Infrastructure;

namespace Omedicall.Api.Features.Content;

public sealed record ArticleSummaryDto(Guid Id, string Title, string Slug, string Summary, string FeaturedImageUrl, string Category, string AuthorName, DateTime PublishedAt);
public sealed record ArticleDetailDto(Guid Id, string Title, string Slug, string Summary, string Body, string FeaturedImageUrl, string Category, string AuthorName, DateTime PublishedAt);

public static class ContentEndpoints
{
    public static IEndpointRouteBuilder MapContentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/content/articles", async (OmedicallDbContext db) =>
            {
                var items = await db.Articles
                    .OrderByDescending(a => a.PublishedAt)
                    .AsNoTracking()
                    .Select(a => new ArticleSummaryDto(a.Id, a.Title, a.Slug, a.Summary, a.FeaturedImageUrl, a.Category, a.AuthorName, a.PublishedAt))
                    .ToListAsync();
                return Results.Ok(items);
            })
            .WithName("ListArticles")
            .WithTags("Content")
            .AllowAnonymous();

        app.MapGet("/api/content/articles/{slug}", async (string slug, OmedicallDbContext db) =>
            {
                var a = await db.Articles.AsNoTracking().FirstOrDefaultAsync(x => x.Slug == slug);
                return a is null ? Results.NotFound() : Results.Ok(new ArticleDetailDto(a.Id, a.Title, a.Slug, a.Summary, a.Body, a.FeaturedImageUrl, a.Category, a.AuthorName, a.PublishedAt));
            })
            .WithName("GetArticle")
            .WithTags("Content")
            .AllowAnonymous();

        return app;
    }
}
