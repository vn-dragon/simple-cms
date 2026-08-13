using System;
using System.Collections.Generic;

namespace simple_cms.Cms.Pages;

/// <summary>One entry in the site navigation.</summary>
public class PageNavigationDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsHomePage { get; set; }
}

/// <summary>
/// Cached shape of the whole menu. Cached as one object rather than per entry, because the
/// navigation is always read as a unit and changes whenever any page changes.
/// </summary>
[Serializable]
public class PageNavigationCacheItem
{
    public List<PageNavigationDto> Items { get; set; } = new();
}
