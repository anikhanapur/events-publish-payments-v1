using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class ExhibitionDocument : BaseEntity
{
    public Guid ExhibitionId { get; private set; }
    public string DocumentType { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public string FileUrl { get; private set; } = null!;
    public long? FileSizeBytes { get; private set; }
    public bool IsPublic { get; private set; }
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private ExhibitionDocument() { }

    public static ExhibitionDocument Create(Guid exhibitionId, string documentType,
        string title, string fileUrl, bool isPublic, string? description = null,
        long? fileSizeBytes = null, int sortOrder = 0) =>
        new() { ExhibitionId = exhibitionId, DocumentType = documentType,
                Title = title, FileUrl = fileUrl, IsPublic = isPublic, Description = description,
                FileSizeBytes = fileSizeBytes, SortOrder = sortOrder };

    public void Update(string title, string documentType, string? description,
        bool isPublic, int sortOrder)
    {
        Title = title; DocumentType = documentType; Description = description;
        IsPublic = isPublic; SortOrder = sortOrder; UpdatedAt = DateTime.UtcNow;
    }
}
