using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace simple_cms.Cms.Pages;

/// <summary>
/// Inherits SkipCount/MaxResultCount/Sorting from ABP, so paging and sorting come from the
/// framework and only the free-text filter is ours.
/// </summary>
public class GetPagesInput : PagedAndSortedResultRequestDto
{
    /// <summary>Case-insensitive match against title or slug.</summary>
    [StringLength(PageConsts.MaxTitleLength)]
    public string? Filter { get; set; }
}
