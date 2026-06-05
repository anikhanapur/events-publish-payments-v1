namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Events;
public record ExhibitionArchived(Guid ExhibitionId, string Slug, Guid ArchivedBy);
