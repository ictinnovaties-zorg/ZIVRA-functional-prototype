using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedAffectedSideDefinitions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AffectedSideDefinition",
                columns: new[] { "Id", "Side" },
                columnTypes: new[] { "integer", "character varying(255)" },
                values: new object[] { 1, "Left" }
            );

            migrationBuilder.InsertData(
                table: "AffectedSideDefinition",
                columns: new[] { "Id", "Side" },
                columnTypes: new[] { "integer", "character varying(255)" },
                values: new object[] { 2, "Right" }
            );

            migrationBuilder.InsertData(
                table: "AffectedSideDefinition",
                columns: new[] { "Id", "Side" },
                columnTypes: new[] { "integer", "character varying(255)" },
                values: new object[] { 3, "Both" }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AffectedSideDefinition",
                keyColumn: "Id",
                keyValue: 1
            );

            migrationBuilder.DeleteData(
                table: "AffectedSideDefinition",
                keyColumn: "Id",
                keyValue: 2
            );

            migrationBuilder.DeleteData(
                table: "AffectedSideDefinition",
                keyColumn: "Id",
                keyValue: 3
            );
        }
    }
}
