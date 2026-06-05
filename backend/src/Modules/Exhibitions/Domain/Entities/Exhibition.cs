using ExhibitionPlatform.Modules.Exhibitions.Domain.Enums;
using ExhibitionPlatform.Modules.Exhibitions.Domain.Events;
using ExhibitionPlatform.SharedKernel.Entities;
using ExhibitionPlatform.SharedKernel.Exceptions;

namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class Exhibition : AuditableEntity
{
    public string Slug { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string? Subtitle { get; private set; }
    public string Description { get; private set; } = null!;
    public string? AboutSubject { get; private set; }
    public string? EditionNumber { get; private set; }
    public string IndustrySector { get; private set; } = null!;
    public Guid? IndustrySectorId { get; private set; }
    public int? ExpectedExhibitorsCount { get; private set; }
    public int? ParticipatingCountriesCount { get; private set; }
    public string VenueName { get; private set; } = null!;
    public string VenueAddress { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string CountryCode { get; private set; } = null!;
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    public string? ExternalUrl { get; private set; }
    public string? TermsConditions { get; private set; }
    public int? MinAge { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string? VisaRequirements { get; private set; }
    public string? Inclusions { get; private set; }
    public string? Exclusions { get; private set; }
    public string? CancellationPolicy { get; private set; }
    public ExhibitionStatus Status { get; internal set; } = ExhibitionStatus.Draft;
    public bool Featured { get; private set; }
    public int ViewCount { get; private set; }
    public int BookingCount { get; private set; }
    public Guid? ParentExhibitionId { get; private set; }

    public ICollection<Package> Packages { get; private set; } = [];
    public ICollection<Category> Categories { get; private set; } = [];
    public ICollection<Tag> Tags { get; private set; } = [];
    public ICollection<ExhibitionMedia> Media { get; private set; } = [];
    public ICollection<ExhibitionFaq> Faqs { get; private set; } = [];
    public ICollection<ExhibitionDocument> Documents { get; private set; } = [];

    private Exhibition() { }

    public static Exhibition Create(
        string slug, string title, string description,
        string industrySector, string venueName, string venueAddress,
        string city, string country, string countryCode,
        DateOnly startDate, DateOnly endDate, Guid createdBy)
    {
        if (endDate < startDate)
            throw new DomainException("End date must be on or after start date.");

        return new Exhibition
        {
            Slug = slug, Title = title, Description = description,
            IndustrySector = industrySector, VenueName = venueName, VenueAddress = venueAddress,
            City = city, Country = country, CountryCode = countryCode,
            StartDate = startDate, EndDate = endDate,
            Status = ExhibitionStatus.Draft,
            CreatedBy = createdBy, UpdatedBy = createdBy
        };
    }

    public void Update(
        string title, string? subtitle, string description, string? aboutSubject,
        string? editionNumber, string industrySector, int? expectedExhibitorsCount,
        int? participatingCountriesCount, string venueName, string venueAddress,
        string city, string country, string countryCode, decimal? latitude, decimal? longitude,
        string? externalUrl, string? termsConditions, int? minAge,
        DateOnly startDate, DateOnly endDate,
        string? visaRequirements, string? inclusions, string? exclusions,
        string? cancellationPolicy, bool featured, Guid updatedBy)
    {
        if (endDate < startDate)
            throw new DomainException("End date must be on or after start date.");

        Title = title; Subtitle = subtitle; Description = description;
        AboutSubject = aboutSubject; EditionNumber = editionNumber;
        IndustrySector = industrySector;
        ExpectedExhibitorsCount = expectedExhibitorsCount;
        ParticipatingCountriesCount = participatingCountriesCount;
        VenueName = venueName; VenueAddress = venueAddress;
        City = city; Country = country; CountryCode = countryCode;
        Latitude = latitude; Longitude = longitude;
        ExternalUrl = externalUrl; TermsConditions = termsConditions; MinAge = minAge;
        StartDate = startDate; EndDate = endDate;
        VisaRequirements = visaRequirements; Inclusions = inclusions;
        Exclusions = exclusions; CancellationPolicy = cancellationPolicy;
        Featured = featured; UpdatedBy = updatedBy; UpdatedAt = DateTime.UtcNow;

        if (Status == ExhibitionStatus.Published)
            Status = ExhibitionStatus.Draft;
    }

    public void Publish(Guid publishedBy)
    {
        ValidatePublishGate();
        Status = ExhibitionStatus.Published;
        UpdatedBy = publishedBy; UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new ExhibitionPublished(Id, Slug, publishedBy));
    }

    public void Archive(Guid archivedBy)
    {
        if (Status == ExhibitionStatus.Draft)
            throw new DomainException("Cannot archive a draft exhibition.");
        Status = ExhibitionStatus.Archived;
        UpdatedBy = archivedBy; UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new ExhibitionArchived(Id, Slug, archivedBy));
    }

    public void Unarchive(Guid unarchiveBy)
    {
        if (Status != ExhibitionStatus.Archived)
            throw new DomainException("Only archived exhibitions can be unarchived.");
        Status = ExhibitionStatus.Draft;
        UpdatedBy = unarchiveBy; UpdatedAt = DateTime.UtcNow;
    }

    public void IncrementViewCount() => ViewCount++;
    public void IncrementBookingCount() => BookingCount++;

    private void ValidatePublishGate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(Title)) errors.Add("Title is required.");
        if (string.IsNullOrWhiteSpace(Description)) errors.Add("Description is required.");
        if (string.IsNullOrWhiteSpace(IndustrySector)) errors.Add("Industry sector is required.");
        if (string.IsNullOrWhiteSpace(VenueName)) errors.Add("Venue name is required.");
        if (!Media.Any(m => m.IsCover)) errors.Add("At least one cover image is required.");
        if (!Packages.Any(p => p.IsActive && p.RoomOptions.Any(ro => ro.Currency == "USD")))
            errors.Add("At least one active package with USD pricing is required.");
        if (Status != ExhibitionStatus.Draft) errors.Add("Only draft exhibitions can be published.");
        if (errors.Count > 0)
            throw new DomainException($"Publish gate failed: {string.Join(" ", errors)}");
    }
}
