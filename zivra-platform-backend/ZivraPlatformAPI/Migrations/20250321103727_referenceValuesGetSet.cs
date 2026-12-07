using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class referenceValuesGetSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HighReferenceValue",
                table: "Game",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HighReferenceValueUnit",
                table: "Game",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LowReferenceValue",
                table: "Game",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LowReferenceValueUnit",
                table: "Game",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HighReferenceValue",
                table: "Game");

            migrationBuilder.DropColumn(
                name: "HighReferenceValueUnit",
                table: "Game");

            migrationBuilder.DropColumn(
                name: "LowReferenceValue",
                table: "Game");

            migrationBuilder.DropColumn(
                name: "LowReferenceValueUnit",
                table: "Game");
        }
    }
}
