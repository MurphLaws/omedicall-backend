namespace Omedicall.Api.Domain;

public sealed class Article
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public required string Summary { get; set; }
    public required string Body { get; set; }
    public required string FeaturedImageUrl { get; set; }
    public required string Category { get; set; }
    public required string AuthorName { get; set; }
    public DateTime PublishedAt { get; set; }
}
