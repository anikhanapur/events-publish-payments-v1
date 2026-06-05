using ExhibitionPlatform.Modules.Exhibitions.Domain.Enums;
using ExhibitionPlatform.SharedKernel.Entities;
using ExhibitionPlatform.SharedKernel.Exceptions;

namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class Package : BaseEntity
{
    public Guid ExhibitionId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public string HotelName { get; private set; } = null!;
    public HotelTier HotelTier { get; private set; }
    public int? HotelStarRating { get; private set; }
    public string? HotelAddress { get; private set; }
    public string? HotelAmenities { get; private set; }
    public string? HotelImageUrl { get; private set; }
    public int DurationNights { get; private set; }
    public int ExhibitionEntryDays { get; private set; }
    public bool IsActive { get; private set; } = true;
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public ICollection<PackageRoomOption> RoomOptions { get; private set; } = [];
    public ICollection<PackageItinerary> Itinerary { get; private set; } = [];

    private Package() { }

    public static Package Create(
        Guid exhibitionId, string name, string hotelName, HotelTier hotelTier,
        int durationNights, int exhibitionEntryDays, string? description = null,
        int? hotelStarRating = null, int sortOrder = 0)
    {
        if (durationNights <= 0) throw new DomainException("Duration must be at least 1 night.");
        if (exhibitionEntryDays <= 0) throw new DomainException("Exhibition entry days must be at least 1.");
        return new Package
        {
            ExhibitionId = exhibitionId, Name = name, Description = description,
            HotelName = hotelName, HotelTier = hotelTier, HotelStarRating = hotelStarRating,
            DurationNights = durationNights, ExhibitionEntryDays = exhibitionEntryDays,
            SortOrder = sortOrder
        };
    }

    public void Update(string name, string hotelName, HotelTier hotelTier,
        int durationNights, int exhibitionEntryDays, string? description,
        int? hotelStarRating, string? hotelAddress, bool isActive, int sortOrder)
    {
        Name = name; HotelName = hotelName; HotelTier = hotelTier;
        DurationNights = durationNights; ExhibitionEntryDays = exhibitionEntryDays;
        Description = description; HotelStarRating = hotelStarRating;
        HotelAddress = hotelAddress; IsActive = isActive; SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }
}
