using ExhibitionPlatform.Modules.Exhibitions.Domain.Enums;
using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class ExhibitionMedia : BaseEntity
{
    public Guid ExhibitionId { get; private set; }
    public MediaType MediaType { get; private set; }
    public string Url { get; private set; } = null!;
    public string? CloudflareImageId { get; private set; }
    public string? AltText { get; private set; }
    public string? Caption { get; private set; }
    public bool IsCover { get; private set; }
    public long? FileSizeBytes { get; private set; }
    public int? DurationSeconds { get; private set; }
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private ExhibitionMedia() { }

    public static ExhibitionMedia Create(Guid exhibitionId, MediaType mediaType, string url,
        string? cloudflareImageId, string? altText, bool isCover, long? fileSizeBytes,
        int sortOrder = 0) =>
        new() { ExhibitionId = exhibitionId, MediaType = mediaType, Url = url,
                CloudflareImageId = cloudflareImageId, AltText = altText,
                IsCover = isCover, FileSizeBytes = fileSizeBytes, SortOrder = sortOrder };
}
