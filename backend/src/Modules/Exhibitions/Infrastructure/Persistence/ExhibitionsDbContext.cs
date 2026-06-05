using ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExhibitionPlatform.Modules.Exhibitions.Infrastructure.Persistence;

public class ExhibitionsDbContext(DbContextOptions<ExhibitionsDbContext> options)
    : DbContext(options)
{
    // Exhibition catalog
    public DbSet<Exhibition> Exhibitions => Set<Exhibition>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageRoomOption> PackageRoomOptions => Set<PackageRoomOption>();
    public DbSet<PackageItinerary> PackageItineraries => Set<PackageItinerary>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ExhibitionMedia> ExhibitionMedia => Set<ExhibitionMedia>();
    public DbSet<ExhibitionFaq> ExhibitionFaqs => Set<ExhibitionFaq>();
    public DbSet<ExhibitionDocument> ExhibitionDocuments => Set<ExhibitionDocument>();
    public DbSet<IndustrySector> IndustrySectors => Set<IndustrySector>();

    // Enquiries
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
    public DbSet<EnquiryResponse> EnquiryResponses => Set<EnquiryResponse>();

    // Newsletter
    public DbSet<NewsletterSignup> NewsletterSignups => Set<NewsletterSignup>();

    // Operational
    public DbSet<AuditLogEntry> AuditLog => Set<AuditLogEntry>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();
    public DbSet<PlatformSetting> PlatformSettings => Set<PlatformSetting>();
    public DbSet<InvoiceSequence> InvoiceSequences => Set<InvoiceSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureExhibitions(modelBuilder);
        ConfigurePackages(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureTags(modelBuilder);
        ConfigureMedia(modelBuilder);
        ConfigureEnquiries(modelBuilder);
        ConfigureOperational(modelBuilder);
        ConfigureIndustrySectors(modelBuilder);
        ConfigureNewsletter(modelBuilder);
        SeedPlatformSettings(modelBuilder);
        SeedIndustrySectors(modelBuilder);
    }

    private static void ConfigureExhibitions(ModelBuilder m)
    {
        m.Entity<Exhibition>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Slug).HasMaxLength(255).IsRequired();
            b.HasIndex(e => e.Slug).IsUnique();
            b.Property(e => e.Title).HasMaxLength(500).IsRequired();
            b.Property(e => e.Subtitle).HasMaxLength(500);
            b.Property(e => e.IndustrySector).HasMaxLength(255).IsRequired();
            b.Property(e => e.EditionNumber).HasMaxLength(100);
            b.Property(e => e.VenueName).HasMaxLength(500).IsRequired();
            b.Property(e => e.City).HasMaxLength(255).IsRequired();
            b.Property(e => e.Country).HasMaxLength(255).IsRequired();
            b.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
            b.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
            b.Property(e => e.VisaRequirements).HasColumnType("jsonb");
            b.Property(e => e.Inclusions).HasColumnType("jsonb");
            b.Property(e => e.Exclusions).HasColumnType("jsonb");
            b.Property(e => e.CancellationPolicy).HasColumnType("jsonb");
            b.Property(e => e.Latitude).HasColumnType("decimal(10,8)");
            b.Property(e => e.Longitude).HasColumnType("decimal(11,8)");

            b.HasOne<IndustrySector>().WithMany()
                .HasForeignKey(e => e.IndustrySectorId).OnDelete(DeleteBehavior.SetNull);

            b.HasMany(e => e.Packages).WithOne()
                .HasForeignKey(p => p.ExhibitionId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.Media).WithOne()
                .HasForeignKey(m => m.ExhibitionId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.Faqs).WithOne()
                .HasForeignKey(f => f.ExhibitionId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(e => e.Documents).WithOne()
                .HasForeignKey(d => d.ExhibitionId).OnDelete(DeleteBehavior.Cascade);

            b.HasMany(e => e.Categories).WithMany()
                .UsingEntity(j => j.ToTable("exhibition_categories"));
            b.HasMany(e => e.Tags).WithMany()
                .UsingEntity(j => j.ToTable("exhibition_tags"));

            b.HasIndex(e => e.Status);
            b.HasIndex(e => new { e.StartDate, e.EndDate });
            b.HasIndex(e => new { e.CountryCode, e.City });
            b.HasIndex(e => e.IndustrySector);
            b.HasIndex(e => e.Featured);
            b.HasIndex(e => e.BookingCount);
            b.HasIndex(e => e.UpdatedAt);
            b.HasQueryFilter(e => e.DeletedAt == null);
            b.ToTable("exhibitions");
        });
    }

    private static void ConfigurePackages(ModelBuilder m)
    {
        m.Entity<Package>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Name).HasMaxLength(500).IsRequired();
            b.Property(p => p.HotelName).HasMaxLength(500).IsRequired();
            b.Property(p => p.HotelTier).HasConversion<string>().HasMaxLength(50);
            b.Property(p => p.HotelAmenities).HasColumnType("jsonb");
            b.HasMany(p => p.RoomOptions).WithOne()
                .HasForeignKey(r => r.PackageId).OnDelete(DeleteBehavior.Cascade);
            b.HasMany(p => p.Itinerary).WithOne()
                .HasForeignKey(i => i.PackageId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(p => p.ExhibitionId);
            b.ToTable("packages");
        });

        m.Entity<PackageRoomOption>(b =>
        {
            b.HasKey(r => r.Id);
            b.Property(r => r.RoomType).HasConversion<string>().HasMaxLength(50);
            b.Property(r => r.Amount).HasColumnType("decimal(12,2)");
            b.Property(r => r.Currency).HasMaxLength(3).IsRequired();
            b.HasIndex(r => new { r.PackageId, r.RoomType, r.Currency }).IsUnique();
            b.ToTable("package_room_options");
        });

        m.Entity<PackageItinerary>(b =>
        {
            b.HasKey(i => i.Id);
            b.Property(i => i.Title).HasMaxLength(500).IsRequired();
            b.Property(i => i.LocationDetail).HasMaxLength(500);
            b.HasIndex(i => new { i.PackageId, i.DayNumber });
            b.ToTable("package_itinerary");
        });
    }

    private static void ConfigureCategories(ModelBuilder m)
    {
        m.Entity<Category>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).HasMaxLength(255).IsRequired();
            b.Property(c => c.Slug).HasMaxLength(255).IsRequired();
            b.HasIndex(c => c.Slug).IsUnique();
            b.HasMany(c => c.Children).WithOne()
                .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.SetNull);
            b.HasIndex(c => c.ParentId);
            b.ToTable("categories");
        });
    }

    private static void ConfigureTags(ModelBuilder m)
    {
        m.Entity<Tag>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Name).HasMaxLength(100).IsRequired();
            b.Property(t => t.Slug).HasMaxLength(100).IsRequired();
            b.HasIndex(t => t.Name).IsUnique();
            b.HasIndex(t => t.Slug).IsUnique();
            b.ToTable("tags");
        });
    }

    private static void ConfigureMedia(ModelBuilder m)
    {
        m.Entity<ExhibitionMedia>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.MediaType).HasConversion<string>().HasMaxLength(50);
            b.Property(x => x.AltText).HasMaxLength(500);
            b.Property(x => x.Url).IsRequired();
            b.HasIndex(x => x.ExhibitionId);
            // Partial unique index for cover image enforced via raw SQL migration
            b.ToTable("exhibition_media");
        });

        m.Entity<ExhibitionFaq>(b =>
        {
            b.HasKey(f => f.Id);
            b.HasIndex(f => f.ExhibitionId);
            b.ToTable("exhibition_faqs");
        });

        m.Entity<ExhibitionDocument>(b =>
        {
            b.HasKey(d => d.Id);
            b.Property(d => d.DocumentType).HasMaxLength(100).IsRequired();
            b.Property(d => d.Title).HasMaxLength(500).IsRequired();
            b.HasIndex(d => new { d.ExhibitionId, d.SortOrder });
            b.ToTable("exhibition_documents");
        });
    }

    private static void ConfigureEnquiries(ModelBuilder m)
    {
        m.Entity<Enquiry>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Source).HasConversion<string>().HasMaxLength(50);
            b.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
            b.Property(e => e.GuestName).HasMaxLength(500);
            b.Property(e => e.GuestEmail).HasMaxLength(255);
            b.Property(e => e.GuestPhone).HasMaxLength(50);
            b.Property(e => e.Subject).HasMaxLength(500);
            b.HasMany(e => e.Responses).WithOne()
                .HasForeignKey(r => r.EnquiryId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(e => new { e.Status, e.CreatedAt });
            b.HasIndex(e => e.ExhibitionId);
            b.ToTable("enquiries");
        });

        m.Entity<EnquiryResponse>(b =>
        {
            b.HasKey(r => r.Id);
            b.HasIndex(r => new { r.EnquiryId, r.CreatedAt });
            b.ToTable("enquiry_responses");
        });
    }

    private static void ConfigureOperational(ModelBuilder m)
    {
        m.Entity<AuditLogEntry>(b =>
        {
            b.HasKey(a => a.Id);
            b.Property(a => a.Action).HasMaxLength(100).IsRequired();
            b.Property(a => a.EntityType).HasMaxLength(100).IsRequired();
            b.Property(a => a.OldValue).HasColumnType("jsonb");
            b.Property(a => a.NewValue).HasColumnType("jsonb");
            b.HasIndex(a => new { a.EntityType, a.EntityId });
            b.HasIndex(a => new { a.UserId, a.CreatedAt });
            b.HasIndex(a => a.CreatedAt);
            b.ToTable("audit_log");
        });

        m.Entity<OutboxMessage>(b =>
        {
            b.HasKey(o => o.Id);
            b.Property(o => o.Type).HasMaxLength(500).IsRequired();
            b.Property(o => o.Payload).HasColumnType("jsonb").IsRequired();
            b.HasIndex(o => o.ProcessedAt);
            b.ToTable("outbox_messages");
        });

        m.Entity<IdempotencyKey>(b =>
        {
            b.HasKey(k => k.Key);
            b.Property(k => k.Endpoint).HasMaxLength(500).IsRequired();
            b.HasIndex(k => k.ExpiresAt);
            b.ToTable("idempotency_keys");
        });

        m.Entity<PlatformSetting>(b =>
        {
            b.HasKey(s => s.Key);
            b.Property(s => s.Key).HasMaxLength(255);
            b.Property(s => s.Value).HasColumnType("jsonb").IsRequired();
            b.ToTable("platform_settings");
        });

        m.Entity<InvoiceSequence>(b =>
        {
            b.HasKey(s => s.FinancialYear);
            b.Property(s => s.FinancialYear).HasMaxLength(7);
            b.Property(s => s.SequenceName).HasMaxLength(100).IsRequired();
            b.ToTable("invoice_sequences");
        });
    }

    private static void ConfigureIndustrySectors(ModelBuilder m)
    {
        m.Entity<IndustrySector>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.Name).HasMaxLength(255).IsRequired();
            b.Property(s => s.Slug).HasMaxLength(255).IsRequired();
            b.HasIndex(s => s.Name).IsUnique();
            b.HasIndex(s => s.Slug).IsUnique();
            b.HasIndex(s => s.IsActive);
            b.ToTable("industry_sectors");
        });
    }

    private static void ConfigureNewsletter(ModelBuilder m)
    {
        m.Entity<NewsletterSignup>(b =>
        {
            b.HasKey(n => n.Id);
            b.Property(n => n.Email).HasMaxLength(255).IsRequired();
            b.HasIndex(n => n.Email).IsUnique();
            b.ToTable("newsletter_signups");
        });
    }

    private static void SeedPlatformSettings(ModelBuilder m)
    {
        m.Entity<PlatformSetting>().HasData(
            new PlatformSetting { Key = "plausible_analytics_enabled",    Value = "false", Description = "Toggle Plausible analytics on/off" },
            new PlatformSetting { Key = "plausible_domain",               Value = "null",  Description = "Plausible Analytics domain (e.g. yourdomain.com)" },
            new PlatformSetting { Key = "support_whatsapp_number",        Value = "null",  Description = "WhatsApp Business number for chat button" },
            new PlatformSetting { Key = "support_email",                  Value = "null",  Description = "Support email shown on Contact page" },
            new PlatformSetting { Key = "hero_exhibition_id",             Value = "null",  Description = "UUID of exhibition shown in homepage hero" },
            new PlatformSetting { Key = "ms_teams_webhook_url",           Value = "null",  Description = "MS Teams incoming webhook URL. Null = Teams notifications disabled." },
            new PlatformSetting { Key = "whatsapp_transactional_enabled", Value = "false", Description = "Enable WhatsApp transactional messages (after Meta template approval)" },
            new PlatformSetting { Key = "cloudflare_images_account_hash", Value = "null",  Description = "Cloudflare Images account hash for delivery URLs" },
            new PlatformSetting { Key = "cloudflare_api_token",           Value = "null",  Description = "Cloudflare API token (cache purge + Images upload)" },
            new PlatformSetting { Key = "cloudflare_zone_id",             Value = "null",  Description = "Cloudflare Zone ID for cache purge" }
        );
    }

    private static void SeedIndustrySectors(ModelBuilder m)
    {
        var sectors = new[]
        {
            ("Furniture", "furniture", 0), ("Marble & Stone", "marble-stone", 1),
            ("Electronics", "electronics", 2), ("Apparel & Textile", "apparel-textile", 3),
            ("Food & Beverage", "food-beverage", 4), ("Jewellery", "jewellery", 5),
            ("Industrial", "industrial", 6), ("Automotive", "automotive", 7),
            ("Healthcare", "healthcare", 8), ("General Trade", "general-trade", 9),
        };
        m.Entity<IndustrySector>().HasData(sectors.Select(s => new
        {
            Id = Guid.NewGuid(),
            Name = s.Item1, Slug = s.Item2, SortOrder = s.Item3,
            IsActive = true,
            CreatedAt = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc)
        }).ToArray());
    }
}
