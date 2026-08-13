using System;
using Volo.Abp.Application.Dtos;

namespace simple_cms.Cms.Pages;

/// <summary>Full page, including the body. Returned by get/create/update.</summary>
public class PageDto : AuditedEntityDto<Guid>
{
    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsMarkdown { get; set; }

    public bool IsHomePage { get; set; }
}
