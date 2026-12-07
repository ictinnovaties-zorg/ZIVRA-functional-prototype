using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AffectedSideDefinition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Side = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AffectedSideDefinition", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    TherapistId = table.Column<string>(type: "text", nullable: false),
                    CompensationThresholdYellow = table.Column<int>(type: "integer", nullable: false),
                    YellowCompensationUsesGlobal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CompensationThresholdRed = table.Column<int>(type: "integer", nullable: false),
                    RedCompensationUsesGlobal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    AffectedSideId = table.Column<int>(type: "integer", nullable: false),
                    ShowLogs = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientSettings_AffectedSideDefinition_AffectedSideId",
                        column: x => x.AffectedSideId,
                        principalTable: "AffectedSideDefinition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientSettings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientSettings_Therapist",
                        column: x => x.TherapistId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientSettings_AffectedSideId",
                table: "PatientSettings",
                column: "AffectedSideId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSettings_TherapistId",
                table: "PatientSettings",
                column: "TherapistId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSettings_UserId",
                table: "PatientSettings",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientSettings");

            migrationBuilder.DropTable(
                name: "AffectedSideDefinition");
        }
    }
}
