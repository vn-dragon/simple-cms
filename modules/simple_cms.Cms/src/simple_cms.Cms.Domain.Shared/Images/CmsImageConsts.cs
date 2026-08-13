using System;
using System.Collections.Generic;

namespace simple_cms.Cms.Images;

public static class CmsImageConsts
{
    public const int MaxFileSizeBytes = 5 * 1024 * 1024;

    /// <summary>
    /// Allow-list rather than a block-list. SVG is deliberately excluded: it can carry
    /// script and would be served from our own origin.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> AllowedContentTypes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".gif"] = "image/gif",
            [".webp"] = "image/webp"
        };
}
