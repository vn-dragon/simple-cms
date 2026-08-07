using Volo.Abp;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Thrown when a slug is already taken. ABP turns a <see cref="BusinessException"/> into a
/// 403/400-style error response carrying the localized message instead of a 500.
/// </summary>
public class PageSlugAlreadyExistsException : BusinessException
{
    public PageSlugAlreadyExistsException(string slug)
        : base(CmsErrorCodes.PageSlugAlreadyExists)
    {
        WithData("Slug", slug);
    }
}
