using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class Tag : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    private Tag() { }
    public static Tag Create(string name, string slug) =>
        new() { Name = name, Slug = slug };
}
