using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using simple_cms.Cms.Permissions;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.BlobStoring;
using Volo.Abp.Guids;

namespace simple_cms.Cms.Images;

/// <summary>
/// Written by hand rather than generated from an application service: multipart uploads and
/// raw file responses do not fit ABP's conventional controller shape.
/// </summary>
[Area("cms")]
[Route("api/cms/image")]
public class CmsImageController : AbpControllerBase
{
    private readonly IBlobContainer<CmsImageContainer> _blobContainer;
    private readonly IGuidGenerator _guidGenerator;

    public CmsImageController(IBlobContainer<CmsImageContainer> blobContainer, IGuidGenerator guidGenerator)
    {
        _blobContainer = blobContainer;
        _guidGenerator = guidGenerator;
    }

    [HttpPost]
    [Authorize(CmsPermissions.Pages.Create)]
    public async Task<ImageUploadResultDto> UploadAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            throw new UserFriendlyException("Please choose a file to upload.");
        }

        if (file.Length > CmsImageConsts.MaxFileSizeBytes)
        {
            throw new UserFriendlyException(
                $"The image is larger than the {CmsImageConsts.MaxFileSizeBytes / 1024 / 1024} MB limit.");
        }

        var extension = Path.GetExtension(file.FileName);

        if (!CmsImageConsts.AllowedContentTypes.ContainsKey(extension))
        {
            throw new UserFriendlyException(
                $"'{extension}' is not an allowed image type. Use JPG, PNG, GIF or WebP.");
        }

        // Generated name, never the client's: stops path traversal and name collisions.
        var blobName = _guidGenerator.Create().ToString("N") + extension.ToLowerInvariant();

        await using var stream = file.OpenReadStream();
        await _blobContainer.SaveAsync(blobName, stream);

        return new ImageUploadResultDto { Url = $"/api/cms/image/{blobName}" };
    }

    /// <summary>Anonymous: images are embedded in publicly rendered pages.</summary>
    [HttpGet("{name}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAsync(string name)
    {
        var extension = Path.GetExtension(name);

        if (!CmsImageConsts.AllowedContentTypes.TryGetValue(extension, out var contentType))
        {
            return NotFound();
        }

        var bytes = await _blobContainer.GetAllBytesOrNullAsync(name);

        if (bytes == null)
        {
            return NotFound();
        }

        return File(bytes, contentType);
    }
}

public class ImageUploadResultDto
{
    public string Url { get; set; } = string.Empty;
}
