using Volo.Abp.BlobStoring;

namespace simple_cms.Cms.Images;

/// <summary>
/// Typed BLOB container for images embedded in page content. The host decides where the
/// bytes actually live (database, file system, S3…) by configuring AbpBlobStoringOptions;
/// the plug-in only names the container.
/// </summary>
[BlobContainerName("cms-images")]
public class CmsImageContainer
{
}
