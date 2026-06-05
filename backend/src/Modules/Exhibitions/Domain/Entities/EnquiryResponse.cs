using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class EnquiryResponse : BaseEntity
{
    public Guid EnquiryId { get; private set; }
    public Guid ResponderId { get; private set; }
    public string Message { get; private set; } = null!;
    public bool SentViaEmail { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private EnquiryResponse() { }

    public static EnquiryResponse Create(Guid enquiryId, Guid responderId, string message,
        bool sentViaEmail = true) =>
        new() { EnquiryId = enquiryId, ResponderId = responderId,
                Message = message, SentViaEmail = sentViaEmail };
}
