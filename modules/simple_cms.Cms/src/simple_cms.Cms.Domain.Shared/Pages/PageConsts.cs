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
}
