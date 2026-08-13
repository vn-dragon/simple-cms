using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace simple_cms.Cms.Pages;

/// <summary>
/// A content entry rendered as a page on the site.
/// </summary>
/// <remarks>
/// <see cref="FullAuditedAggregateRoot{TKey}"/> brings soft delete and creation/
/// modification/deletion auditing; <see cref="IMultiTenant"/> makes ABP filter every
/// query by the current tenant. State changes go through the setters below so the
/// invariants hold no matter who mutates the entity.
/// </remarks>
public class Page : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public virtual Guid? TenantId { get; protected set; }

    public virtual string Title { get; protected set; } = string.Empty;

    /// <summary>URL segment the page is served under. Unique per tenant.</summary>
    public virtual string Slug { get; protected set; } = string.Empty;

    public virtual string Content { get; protected set; } = string.Empty;

    /// <summary>When true, <see cref="Content"/> is Markdown; otherwise it is HTML.</summary>
    public virtual bool IsMarkdown { get; protected set; }

    /// <summary>
    /// The single entry rendered at the site root. Exclusivity is enforced by
    /// <see cref="PageManager.SetAsHomePageAsync"/>, which needs to see the other rows.
    /// </summary>
    public virtual bool IsHomePage { get; protected set; }

    protected Page()
    {
    }

    internal Page(Guid id, string title, string slug, string content, bool isMarkdown, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        SetTitle(title);
        SetSlug(slug);
        SetContent(content);
        IsMarkdown = isMarkdown;
    }

    internal Page SetTitle(string title)
    {
        Title = Check.NotNullOrWhiteSpace(title, nameof(title), PageConsts.MaxTitleLength);
        return this;
    }

    internal Page SetSlug(string slug)
    {
        Slug = Check.NotNullOrWhiteSpace(slug, nameof(slug), PageConsts.MaxSlugLength);
        return this;
    }

    internal Page SetContent(string content)
    {
        Content = Check.NotNullOrWhiteSpace(content, nameof(content), PageConsts.MaxContentLength);
        return this;
    }

    internal Page SetIsMarkdown(bool isMarkdown)
    {
        IsMarkdown = isMarkdown;
        return this;
    }

    internal Page SetHomePage(bool isHomePage)
    {
        IsHomePage = isHomePage;
        return this;
    }
}
