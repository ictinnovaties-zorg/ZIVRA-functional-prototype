using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class Updated_GameBones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameTrackedBone_Game_GameId",
                table: "GameTrackedBone");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameTrackedBone",
                table: "GameTrackedBone");

            migrationBuilder.RenameTable(
                name: "GameTrackedBone",
                newName: "GameTrackedBones");

            migrationBuilder.RenameIndex(
                name: "IX_GameTrackedBone_GameId",
                table: "GameTrackedBones",
                newName: "IX_GameTrackedBones_GameId");

            migrationBuilder.AddColumn<string>(
                name: "StandardizedBoneName",
                table: "GameTrackedBones",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameTrackedBones",
                table: "GameTrackedBones",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameTrackedBones_Game_GameId",
                table: "GameTrackedBones",
                column: "GameId",
                principalTable: "Game",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameTrackedBones_Game_GameId",
                table: "GameTrackedBones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GameTrackedBones",
                table: "GameTrackedBones");

            migrationBuilder.DropColumn(
                name: "StandardizedBoneName",
                table: "GameTrackedBones");

            migrationBuilder.RenameTable(
                name: "GameTrackedBones",
                newName: "GameTrackedBone");

            migrationBuilder.RenameIndex(
                name: "IX_GameTrackedBones_GameId",
                table: "GameTrackedBone",
                newName: "IX_GameTrackedBone_GameId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GameTrackedBone",
                table: "GameTrackedBone",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GameTrackedBone_Game_GameId",
                table: "GameTrackedBone",
                column: "GameId",
                principalTable: "Game",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
