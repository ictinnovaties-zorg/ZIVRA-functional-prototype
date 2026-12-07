using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedCompensationDefinitions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CompensationTypeDefinition",
                columns: new[] { "Id", "Type" },
                columnTypes: new[] { "integer", "character varying(1000)" },
                values: new object[] { 1, "Shoulder elevation" }
            );

            migrationBuilder.InsertData(
                table: "BodypartDefinition",
                columns: new[] { "Id", "Name" },
                columnTypes: new[] { "integer", "character varying(1000)" },
                values: new object[] { 1, "Left shoulder" }
            );

            migrationBuilder.InsertData(
                table: "BodypartDefinition",
                columns: new[] { "Id", "Name" },
                columnTypes: new[] { "integer", "character varying(1000)" },
                values: new object[] { 2, "Right shoulder" }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
