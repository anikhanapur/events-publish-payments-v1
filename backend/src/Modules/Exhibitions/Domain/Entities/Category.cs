using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; private set; }
    public Guid? ParentId { get; private set; }
    public string? IconUrl { get; private set; }
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    public ICollection<Category> Children { get; private set; } = [];

    private Category() { }

    public static Category Create(string name, string slug, string? description = null,
        Guid? parentId = null, string? iconUrl = null, int sortOrder = 0) =>
        new() { Name = name, Slug = slug, Description = description,
                ParentId = parentId, IconUrl = iconUrl, SortOrder = sortOrder };

    public void Update(string name, string slug, string? description,
        Guid? parentId, string? iconUrl, int sortOrder)
    {
        Name = name; Slug = slug; Description = description;
        ParentId = parentId; IconUrl = iconUrl; SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }
}
