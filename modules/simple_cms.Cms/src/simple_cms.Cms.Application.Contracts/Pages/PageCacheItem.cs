using System;

namespace simple_cms.Cms.Pages;

/// <summary>
/// What the public read path keeps in the distributed cache: everything needed to render a
/// page, so a site visit costs a cache hit instead of a database round trip.
/// </summary>
[Serializable]
public class PageCacheItem
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsMarkdown { get; set; }
}
