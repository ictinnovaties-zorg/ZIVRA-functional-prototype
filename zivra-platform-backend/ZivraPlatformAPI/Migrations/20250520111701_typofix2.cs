using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class typofix2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Excercise_Session_SessionId",
                table: "Excercise");

            migrationBuilder.DropForeignKey(
                name: "FK_GameMetricValue_Excercise_ExerciseId",
                table: "GameMetricValue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Excercise",
                table: "Excercise");

            migrationBuilder.RenameTable(
                name: "Excercise",
                newName: "Exercise");

            migrationBuilder.RenameIndex(
                name: "IX_Excercise_SessionId",
                table: "Exercise",
                newName: "IX_Exercise_SessionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Exercise",
                table: "Exercise",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Exercise_Session_SessionId",
                table: "Exercise",
                column: "SessionId",
                principalTable: "Session",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GameMetricValue_Exercise_ExerciseId",
                table: "GameMetricValue",
                column: "ExerciseId",
                principalTable: "Exercise",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exercise_Session_SessionId",
                table: "Exercise");

            migrationBuilder.DropForeignKey(
                name: "FK_GameMetricValue_Exercise_ExerciseId",
                table: "GameMetricValue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Exercise",
                table: "Exercise");

            migrationBuilder.RenameTable(
                name: "Exercise",
                newName: "Excercise");

            migrationBuilder.RenameIndex(
                name: "IX_Exercise_SessionId",
                table: "Excercise",
                newName: "IX_Excercise_SessionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Excercise",
                table: "Excercise",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Excercise_Session_SessionId",
                table: "Excercise",
                column: "SessionId",
                principalTable: "Session",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GameMetricValue_Excercise_ExerciseId",
                table: "GameMetricValue",
                column: "ExerciseId",
                principalTable: "Excercise",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
