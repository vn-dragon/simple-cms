using System.ComponentModel.DataAnnotations;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Write model for create and update. The annotations are what produce ABP's structured
/// 400 response (<c>error.validationErrors</c>) before the request ever reaches the domain.
/// </summary>
public class CreateUpdatePageDto
{
    [Required]
    [StringLength(PageConsts.MaxTitleLength)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(PageConsts.MaxSlugLength)]
    [RegularExpression(PageConsts.SlugRegex,
        ErrorMessage = "The slug must be lower-case words separated by single hyphens, e.g. 'about-us'.")]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [StringLength(PageConsts.MaxContentLength)]
    public string Content { get; set; } = string.Empty;

    /// <summary>Content is Markdown when true, raw HTML when false.</summary>
    public bool IsMarkdown { get; set; }
}
