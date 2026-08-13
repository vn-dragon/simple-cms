namespace simple_cms.Cms.Pages;

public static class PageConsts
{
    public const int MaxTitleLength = 128;

    public const int MaxSlugLength = 128;

    /// <summary>Rendered HTML/Markdown body. Capped so an oversized post fails
    /// validation with a clear message instead of a database exception.</summary>
    public const int MaxContentLength = 1024 * 1024;

    /// <summary>Lower-case words separated by single hyphens, e.g. "about-us".</summary>
    public const string SlugRegex = "^[a-z0-9]+(?:-[a-z0-9]+)*$";

    /// <summary>Cache key for the home page. Underscores cannot appear in a slug
    /// (see <see cref="SlugRegex"/>), so this can never collide with a real one.</summary>
    public const string HomePageCacheKey = "__home__";

    /// <summary>Single key for the cached navigation, which is always read as a unit.</summary>
    public const string NavigationCacheKey = "__navigation__";
}
