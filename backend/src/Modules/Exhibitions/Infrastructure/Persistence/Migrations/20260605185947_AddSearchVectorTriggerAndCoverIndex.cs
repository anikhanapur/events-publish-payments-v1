using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExhibitionPlatform.Modules.Exhibitions.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchVectorTriggerAndCoverIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Full-text search trigger — keeps search_vector current on insert/update
            migrationBuilder.Sql(@"
CREATE OR REPLACE FUNCTION exhibitions_search_vector_update() RETURNS trigger AS $$
BEGIN
  NEW.search_vector :=
    setweight(to_tsvector('english', coalesce(NEW.title, '')), 'A') ||
    setweight(to_tsvector('english', coalesce(NEW.city, '')), 'B') ||
    setweight(to_tsvector('english', coalesce(NEW.country, '')), 'B') ||
    setweight(to_tsvector('english', coalesce(NEW.industry_sector, '')), 'B') ||
    setweight(to_tsvector('english', coalesce(NEW.venue_name, '')), 'C') ||
    setweight(to_tsvector('english', coalesce(NEW.description, '')), 'D');
  RETURN NEW;
END $$ LANGUAGE plpgsql;

CREATE TRIGGER exhibitions_search_vector_trigger
  BEFORE INSERT OR UPDATE ON exhibitions
  FOR EACH ROW EXECUTE FUNCTION exhibitions_search_vector_update();
");

            // Partial unique index: one cover image per exhibition
            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX uq_exhibition_cover ON exhibition_media(exhibition_id) WHERE is_cover = true;");

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("0b97b769-4c99-405b-8aef-750c438089c9"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("0f0ab2e1-9b7d-4ac5-ab38-49848ffa15d3"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("33716a2c-82cc-4a3e-8f97-8f7f153867d2"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("3aacc42e-2222-465e-9c7d-2fac6d390667"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("49d1e72e-2df2-4065-99f2-58ec6806aea4"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("6d41ae04-4fe3-4b9e-95a7-951194ab96fc"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("cba8c6b3-4033-4e69-8cde-dfa3255c36f8"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("d28a4f52-b5d1-44e3-b806-678da2a6e42e"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("d45434c3-ffc9-4565-8a2e-a44c3d0067c7"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("ff2be81b-5f00-482d-a160-071743864616"));

            migrationBuilder.InsertData(
                table: "industry_sectors",
                columns: new[] { "Id", "CreatedAt", "IsActive", "Name", "Slug", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("0057e477-7568-4389-b229-07453ace3760"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Food & Beverage", "food-beverage", 4, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("3307fc5d-3fa7-4f59-8a47-0ec66c2e1f18"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Marble & Stone", "marble-stone", 1, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("34fc5333-5b65-4624-9d24-4e48041f61cf"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Jewellery", "jewellery", 5, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("365377e7-8a1d-4e2f-9a19-d68ee5691e06"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Automotive", "automotive", 7, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("3b1fd5ea-8451-460f-a436-dd408ea58d59"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Electronics", "electronics", 2, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("96781034-4ad8-4213-ab8d-c6d66d478147"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Healthcare", "healthcare", 8, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("99182bce-b1fb-4274-8b95-3f3f77f8823a"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Industrial", "industrial", 6, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b721ea7a-cb72-4a5c-b031-16c93554af49"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Furniture", "furniture", 0, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f45733ad-ec71-43fd-8d92-e7902a4fb52f"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "Apparel & Textile", "apparel-textile", 3, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f7f54539-8bab-4f39-87f7-7f3dc499991d"), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), true, "General Trade", "general-trade", 9, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "cloudflare_api_token",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "cloudflare_images_account_hash",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "cloudflare_zone_id",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "hero_exhibition_id",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "ms_teams_webhook_url",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "plausible_analytics_enabled",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(2960));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "plausible_domain",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "support_email",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "support_whatsapp_number",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "whatsapp_transactional_enabled",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 47, 601, DateTimeKind.Utc).AddTicks(3270));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS exhibitions_search_vector_trigger ON exhibitions;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS exhibitions_search_vector_update();");
            migrationBuilder.Sql("DROP INDEX IF EXISTS uq_exhibition_cover;");

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("0057e477-7568-4389-b229-07453ace3760"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("3307fc5d-3fa7-4f59-8a47-0ec66c2e1f18"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("34fc5333-5b65-4624-9d24-4e48041f61cf"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("365377e7-8a1d-4e2f-9a19-d68ee5691e06"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("3b1fd5ea-8451-460f-a436-dd408ea58d59"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("96781034-4ad8-4213-ab8d-c6d66d478147"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("99182bce-b1fb-4274-8b95-3f3f77f8823a"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("b721ea7a-cb72-4a5c-b031-16c93554af49"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("f45733ad-ec71-43fd-8d92-e7902a4fb52f"));

            migrationBuilder.DeleteData(
                table: "industry_sectors",
                keyColumn: "Id",
                keyValue: new Guid("f7f54539-8bab-4f39-87f7-7f3dc499991d"));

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

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "cloudflare_api_token",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "cloudflare_images_account_hash",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "cloudflare_zone_id",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "hero_exhibition_id",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "ms_teams_webhook_url",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "plausible_analytics_enabled",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9650));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "plausible_domain",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "support_email",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "support_whatsapp_number",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "platform_settings",
                keyColumn: "Key",
                keyValue: "whatsapp_transactional_enabled",
                column: "UpdatedAt",
                value: new DateTime(2026, 6, 5, 18, 59, 34, 432, DateTimeKind.Utc).AddTicks(9930));
        }
    }
}
