using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class IndustrySector : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    private IndustrySector() { }
    public static IndustrySector Create(string name, string slug, int sortOrder = 0) =>
        new() { Name = name, Slug = slug, SortOrder = sortOrder };
    public void Update(string name, string slug, int sortOrder, bool isActive)
    { Name = name; Slug = slug; SortOrder = sortOrder; IsActive = isActive; UpdatedAt = DateTime.UtcNow; }
}
