using ExhibitionPlatform.SharedKernel.Entities;

namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class PackageItinerary : BaseEntity
{
    public Guid PackageId { get; private set; }
    public int DayNumber { get; private set; }
    public TimeOnly? StartTime { get; private set; }
    public TimeOnly? EndTime { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public string? LocationDetail { get; private set; }
    public bool IsOptional { get; private set; }
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private PackageItinerary() { }

    public static PackageItinerary Create(
        Guid packageId, int dayNumber, string title,
        TimeOnly? startTime = null, TimeOnly? endTime = null,
        string? description = null, string? locationDetail = null,
        bool isOptional = false, int sortOrder = 0) =>
        new()
        {
            PackageId = packageId, DayNumber = dayNumber, Title = title,
            StartTime = startTime, EndTime = endTime, Description = description,
            LocationDetail = locationDetail, IsOptional = isOptional, SortOrder = sortOrder
        };

    public void Update(int dayNumber, string title, TimeOnly? startTime, TimeOnly? endTime,
        string? description, string? locationDetail, bool isOptional, int sortOrder)
    {
        DayNumber = dayNumber; Title = title; StartTime = startTime; EndTime = endTime;
        Description = description; LocationDetail = locationDetail;
        IsOptional = isOptional; SortOrder = sortOrder; UpdatedAt = DateTime.UtcNow;
    }
}
