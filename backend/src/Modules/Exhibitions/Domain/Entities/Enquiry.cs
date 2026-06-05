using ExhibitionPlatform.Modules.Exhibitions.Domain.Enums;
using ExhibitionPlatform.SharedKernel.Entities;
using ExhibitionPlatform.SharedKernel.Exceptions;

namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class Enquiry : BaseEntity
{
    public Guid? UserId { get; private set; }
    public string? GuestName { get; private set; }
    public string? GuestEmail { get; private set; }
    public string? GuestPhone { get; private set; }
    public Guid? ExhibitionId { get; private set; }
    public Guid? PackageId { get; private set; }
    public Guid? RoomOptionId { get; private set; }
    public EnquirySource Source { get; private set; }
    public string? Subject { get; private set; }
    public string Message { get; private set; } = null!;
    public EnquiryStatus Status { get; private set; } = EnquiryStatus.New;
    public Guid? AssignedTo { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; private set; }

    public ICollection<EnquiryResponse> Responses { get; private set; } = [];

    private Enquiry() { }

    public static Enquiry Create(string message, EnquirySource source,
        Guid? userId = null, string? guestName = null, string? guestEmail = null,
        string? guestPhone = null, Guid? exhibitionId = null, Guid? packageId = null,
        Guid? roomOptionId = null, string? subject = null)
    {
        if (userId is null && string.IsNullOrWhiteSpace(guestEmail))
            throw new DomainException("Either user ID or guest email is required.");
        return new Enquiry
        {
            Message = message, Source = source, UserId = userId,
            GuestName = guestName, GuestEmail = guestEmail, GuestPhone = guestPhone,
            ExhibitionId = exhibitionId, PackageId = packageId,
            RoomOptionId = roomOptionId, Subject = subject
        };
    }

    public void UpdateStatus(EnquiryStatus newStatus, Guid updatedBy)
    {
        Status = newStatus;
        if (newStatus == EnquiryStatus.Resolved) ResolvedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Assign(Guid backofficeUserId)
    {
        AssignedTo = backofficeUserId;
        if (Status == EnquiryStatus.New) Status = EnquiryStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
    }
}
