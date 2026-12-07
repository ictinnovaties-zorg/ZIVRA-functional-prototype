using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCompensationValueTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BodypartDefinition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BodypartDefinition", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CompensationTypeDefinition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompensationTypeDefinition", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CompensationValue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameMetricValueId = table.Column<int>(type: "integer", nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BodypartId = table.Column<int>(type: "integer", nullable: false),
                    CompensationTypeId = table.Column<int>(type: "integer", nullable: false),
                    Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompensationValue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompensationValue_BodypartDefinition_BodypartId",
                        column: x => x.BodypartId,
                        principalTable: "BodypartDefinition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompensationValue_CompensationTypeDefinition_CompensationTy~",
                        column: x => x.CompensationTypeId,
                        principalTable: "CompensationTypeDefinition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompensationValue_GameMetricValue_GameMetricValueId",
                        column: x => x.GameMetricValueId,
                        principalTable: "GameMetricValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompensationValue_BodypartId",
                table: "CompensationValue",
                column: "BodypartId");

            migrationBuilder.CreateIndex(
                name: "IX_CompensationValue_CompensationTypeId",
                table: "CompensationValue",
                column: "CompensationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CompensationValue_GameMetricValueId",
                table: "CompensationValue",
                column: "GameMetricValueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompensationValue");

            migrationBuilder.DropTable(
                name: "BodypartDefinition");

            migrationBuilder.DropTable(
                name: "CompensationTypeDefinition");
        }
    }
}
