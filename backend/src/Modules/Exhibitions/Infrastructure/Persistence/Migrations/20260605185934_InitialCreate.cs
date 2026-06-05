using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExhibitionPlatform.Modules.Exhibitions.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "audit_log",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    OldValue = table.Column<string>(type: "jsonb", nullable: true),
                    NewValue = table.Column<string>(type: "jsonb", nullable: true),
                    IpAddress = table.Column<string>(type: "text", nullable: true),
                    UserAgent = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    IconUrl = table.Column<string>(type: "text", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_categories_categories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "enquiries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    GuestName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GuestEmail = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    GuestPhone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: true),
                    PackageId = table.Column<Guid>(type: "uuid", nullable: true),
                    RoomOptionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Subject = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Message = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AssignedTo = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enquiries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "idempotency_keys",
                columns: table => new
                {
                    Key = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Endpoint = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Response = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_idempotency_keys", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "industry_sectors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_industry_sectors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "invoice_sequences",
                columns: table => new
                {
                    FinancialYear = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    SequenceName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice_sequences", x => x.FinancialYear);
                });

            migrationBuilder.CreateTable(
                name: "newsletter_signups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Source = table.Column<string>(type: "text", nullable: false),
                    SubscribedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UnsubscribedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_newsletter_signups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Payload = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Error = table.Column<string>(type: "text", nullable: true),
                    RetryCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outbox_messages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "platform_settings",
                columns: table => new
                {
                    Key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Value = table.Column<string>(type: "jsonb", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_platform_settings", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "tags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "enquiry_responses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EnquiryId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponderId = table.Column<Guid>(type: "uuid", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    SentViaEmail = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enquiry_responses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_enquiry_responses_enquiries_EnquiryId",
                        column: x => x.EnquiryId,
                        principalTable: "enquiries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exhibitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Subtitle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    AboutSubject = table.Column<string>(type: "text", nullable: true),
                    EditionNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IndustrySector = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IndustrySectorId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExpectedExhibitorsCount = table.Column<int>(type: "integer", nullable: true),
                    ParticipatingCountriesCount = table.Column<int>(type: "integer", nullable: true),
                    VenueName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    VenueAddress = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Country = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Latitude = table.Column<decimal>(type: "numeric(10,8)", nullable: true),
                    Longitude = table.Column<decimal>(type: "numeric(11,8)", nullable: true),
                    ExternalUrl = table.Column<string>(type: "text", nullable: true),
                    TermsConditions = table.Column<string>(type: "text", nullable: true),
                    MinAge = table.Column<int>(type: "integer", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    VisaRequirements = table.Column<string>(type: "jsonb", nullable: true),
                    Inclusions = table.Column<string>(type: "jsonb", nullable: true),
                    Exclusions = table.Column<string>(type: "jsonb", nullable: true),
                    CancellationPolicy = table.Column<string>(type: "jsonb", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Featured = table.Column<bool>(type: "boolean", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    BookingCount = table.Column<int>(type: "integer", nullable: false),
                    ParentExhibitionId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exhibitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_exhibitions_industry_sectors_IndustrySectorId",
                        column: x => x.IndustrySectorId,
                        principalTable: "industry_sectors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "exhibition_categories",
                columns: table => new
                {
                    CategoriesId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exhibition_categories", x => new { x.CategoriesId, x.ExhibitionId });
                    table.ForeignKey(
                        name: "FK_exhibition_categories_categories_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_exhibition_categories_exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exhibition_documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    FileUrl = table.Column<string>(type: "text", nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    IsPublic = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exhibition_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_exhibition_documents_exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exhibition_faqs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false),
                    Answer = table.Column<string>(type: "text", nullable: false),
                    IsPublic = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exhibition_faqs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_exhibition_faqs_exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exhibition_media",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    MediaType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    CloudflareImageId = table.Column<string>(type: "text", nullable: true),
                    AltText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Caption = table.Column<string>(type: "text", nullable: true),
                    IsCover = table.Column<bool>(type: "boolean", nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exhibition_media", x => x.Id);
                    table.ForeignKey(
                        name: "FK_exhibition_media_exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exhibition_tags",
                columns: table => new
                {
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exhibition_tags", x => new { x.ExhibitionId, x.TagsId });
                    table.ForeignKey(
                        name: "FK_exhibition_tags_exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_exhibition_tags_tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "packages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExhibitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    HotelName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    HotelTier = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    HotelStarRating = table.Column<int>(type: "integer", nullable: true),
                    HotelAddress = table.Column<string>(type: "text", nullable: true),
                    HotelAmenities = table.Column<string>(type: "jsonb", nullable: true),
                    HotelImageUrl = table.Column<string>(type: "text", nullable: true),
                    DurationNights = table.Column<int>(type: "integer", nullable: false),
                    ExhibitionEntryDays = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_packages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_packages_exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "package_itinerary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PackageId = table.Column<Guid>(type: "uuid", nullable: false),
                    DayNumber = table.Column<int>(type: "integer", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    LocationDetail = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsOptional = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_package_itinerary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_package_itinerary_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "package_room_options",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PackageId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Capacity = table.Column<int>(type: "integer", nullable: true),
                    BookedCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_package_room_options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_package_room_options_packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "industry_sectors",
                columns: new[] { "Id", "CreatedAt", "IsActive", "Name", "Slug", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("0b97b769-4c99-405b-8aef-750c438089c9"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Jewellery", "jewellery", 5, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("0f0ab2e1-9b7d-4ac5-ab38-49848ffa15d3"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Apparel & Textile", "apparel-textile", 3, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33716a2c-82cc-4a3e-8f97-8f7f153867d2"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Furniture", "furniture", 0, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("3aacc42e-2222-465e-9c7d-2fac6d390667"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Industrial", "industrial", 6, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("49d1e72e-2df2-4065-99f2-58ec6806aea4"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Automotive", "automotive", 7, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("6d41ae04-4fe3-4b9e-95a7-951194ab96fc"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Electronics", "electronics", 2, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("cba8c6b3-4033-4e69-8cde-dfa3255c36f8"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Food & Beverage", "food-beverage", 4, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d28a4f52-b5d1-44e3-b806-678da2a6e42e"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Marble & Stone", "marble-stone", 1, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d45434c3-ffc9-4565-8a2e-a44c3d0067c7"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "General Trade", "general-trade", 9, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("ff2be81b-5f00-482d-a160-071743864616"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Healthcare", "healthcare", 8, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "platform_settings",
                columns: new[] { "Key", "Description", "UpdatedAt", "UpdatedBy", "Value" },
                values: new object[,]
                {
                    { "cloudflare_api_token", "Cloudflare API token (cache purge + Images upload)", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "cloudflare_images_account_hash", "Cloudflare Images account hash for delivery URLs", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "cloudflare_zone_id", "Cloudflare Zone ID for cache purge", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "hero_exhibition_id", "UUID of exhibition shown in homepage hero", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "ms_teams_webhook_url", "MS Teams incoming webhook URL. Null = Teams notifications disabled.", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "plausible_analytics_enabled", "Toggle Plausible analytics on/off", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9650), null, "false" },
                    { "plausible_domain", "Plausible Analytics domain (e.g. yourdomain.com)", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "support_email", "Support email shown on Contact page", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "support_whatsapp_number", "WhatsApp Business number for chat button", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "null" },
                    { "whatsapp_transactional_enabled", "Enable WhatsApp transactional messages (after Meta template approval)", new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930), null, "false" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_audit_log_CreatedAt",
                table: "audit_log",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_audit_log_EntityType_EntityId",
                table: "audit_log",
                columns: new[] { "EntityType", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_audit_log_UserId_CreatedAt",
                table: "audit_log",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_categories_ParentId",
                table: "categories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_categories_Slug",
                table: "categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_enquiries_ExhibitionId",
                table: "enquiries",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_enquiries_Status_CreatedAt",
                table: "enquiries",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_enquiry_responses_EnquiryId_CreatedAt",
                table: "enquiry_responses",
                columns: new[] { "EnquiryId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_exhibition_categories_ExhibitionId",
                table: "exhibition_categories",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_exhibition_documents_ExhibitionId_SortOrder",
                table: "exhibition_documents",
                columns: new[] { "ExhibitionId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_exhibition_faqs_ExhibitionId",
                table: "exhibition_faqs",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_exhibition_media_ExhibitionId",
                table: "exhibition_media",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_exhibition_tags_TagsId",
                table: "exhibition_tags",
                column: "TagsId");

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_BookingCount",
                table: "exhibitions",
                column: "BookingCount");

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_CountryCode_City",
                table: "exhibitions",
                columns: new[] { "CountryCode", "City" });

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_Featured",
                table: "exhibitions",
                column: "Featured");

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_IndustrySector",
                table: "exhibitions",
                column: "IndustrySector");

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_IndustrySectorId",
                table: "exhibitions",
                column: "IndustrySectorId");

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_Slug",
                table: "exhibitions",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_StartDate_EndDate",
                table: "exhibitions",
                columns: new[] { "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_Status",
                table: "exhibitions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_exhibitions_UpdatedAt",
                table: "exhibitions",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_idempotency_keys_ExpiresAt",
                table: "idempotency_keys",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_industry_sectors_IsActive",
                table: "industry_sectors",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_industry_sectors_Name",
                table: "industry_sectors",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_industry_sectors_Slug",
                table: "industry_sectors",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_newsletter_signups_Email",
                table: "newsletter_signups",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_outbox_messages_ProcessedAt",
                table: "outbox_messages",
                column: "ProcessedAt");

            migrationBuilder.CreateIndex(
                name: "IX_package_itinerary_PackageId_DayNumber",
                table: "package_itinerary",
                columns: new[] { "PackageId", "DayNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_package_room_options_PackageId_RoomType_Currency",
                table: "package_room_options",
                columns: new[] { "PackageId", "RoomType", "Currency" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_packages_ExhibitionId",
                table: "packages",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_tags_Name",
                table: "tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tags_Slug",
                table: "tags",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_log");

            migrationBuilder.DropTable(
                name: "enquiry_responses");

            migrationBuilder.DropTable(
                name: "exhibition_categories");

            migrationBuilder.DropTable(
                name: "exhibition_documents");

            migrationBuilder.DropTable(
                name: "exhibition_faqs");

            migrationBuilder.DropTable(
                name: "exhibition_media");

            migrationBuilder.DropTable(
                name: "exhibition_tags");

            migrationBuilder.DropTable(
                name: "idempotency_keys");

            migrationBuilder.DropTable(
                name: "invoice_sequences");

            migrationBuilder.DropTable(
                name: "newsletter_signups");

            migrationBuilder.DropTable(
                name: "outbox_messages");

            migrationBuilder.DropTable(
                name: "package_itinerary");

            migrationBuilder.DropTable(
                name: "package_room_options");

            migrationBuilder.DropTable(
                name: "platform_settings");

            migrationBuilder.DropTable(
                name: "enquiries");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "tags");

            migrationBuilder.DropTable(
                name: "packages");

            migrationBuilder.DropTable(
                name: "exhibitions");

            migrationBuilder.DropTable(
                name: "industry_sectors");
        }
    }
}
