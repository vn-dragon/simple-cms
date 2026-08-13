using System;
using Volo.Abp.Application.Dtos;

namespace simple_cms.Cms.Pages;

/// <summary>
/// List projection. Deliberately omits <c>Content</c> so listing pages does not transfer
/// a megabyte of HTML per row.
/// </summary>
public class PageListDto : AuditedEntityDto<Guid>
{
    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsMarkdown { get; set; }

    public bool IsHomePage { get; set; }
}
