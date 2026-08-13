using System;

namespace simple_cms.Cms.Pages;

/// <summary>
/// What an anonymous visitor gets. Carries no auditing fields — they are neither cached
/// nor any of a visitor's business.
/// </summary>
public class PublicPageDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsMarkdown { get; set; }
}
