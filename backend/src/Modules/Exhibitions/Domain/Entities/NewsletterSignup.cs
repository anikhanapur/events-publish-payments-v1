using ExhibitionPlatform.SharedKernel.Entities;
namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class NewsletterSignup : BaseEntity
{
    public string Email { get; private set; } = null!;
    public string Source { get; private set; } = "homepage";
    public DateTime SubscribedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UnsubscribedAt { get; private set; }
    private NewsletterSignup() { }
    public static NewsletterSignup Create(string email, string source = "homepage") =>
        new() { Email = email.ToLowerInvariant(), Source = source };
}
