using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class ExhibitionFaq : BaseEntity
{
    public Guid ExhibitionId { get; private set; }
    public string Question { get; private set; } = null!;
    public string Answer { get; private set; } = null!;
    public bool IsPublic { get; private set; } = true;
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private ExhibitionFaq() { }

    public static ExhibitionFaq Create(Guid exhibitionId, string question, string answer,
        bool isPublic = true, int sortOrder = 0) =>
        new() { ExhibitionId = exhibitionId, Question = question,
                Answer = answer, IsPublic = isPublic, SortOrder = sortOrder };

    public void Update(string question, string answer, bool isPublic, int sortOrder)
    {
        Question = question; Answer = answer; IsPublic = isPublic;
        SortOrder = sortOrder; UpdatedAt = DateTime.UtcNow;
    }
}
