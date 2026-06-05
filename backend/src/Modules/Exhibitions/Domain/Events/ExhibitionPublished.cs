namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Events;
public record ExhibitionPublished(Guid ExhibitionId, string Slug, Guid PublishedBy);
