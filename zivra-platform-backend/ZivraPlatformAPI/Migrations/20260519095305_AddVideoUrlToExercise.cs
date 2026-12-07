using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoUrlToExercise : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VideoUrl",
                table: "Exercise",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "Exercise");
        }
    }
}
