using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZivraPlatformAPI.Migrations
{
    /// <inheritdoc />
    public partial class CreateSettingsForExistingPatientsAndTherapists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO ""GlobalSettings"" (
                    ""TherapistId"",
                    ""GlobalCompensationThresholdYellow"",
                    ""GlobalCompensationThresholdRed""
                )
                SELECT DISTINCT u.""TherapistId"",
                    20,
                    40
                FROM ""AspNetUsers"" u
                WHERE u.""TherapistId"" IS NOT NULL
                AND u.""TherapistId"" NOT IN (SELECT ""TherapistId"" FROM ""GlobalSettings"")
            ");

            migrationBuilder.Sql(@"
                INSERT INTO ""PatientSettings"" (
                    ""UserId"", 
                    ""TherapistId"", 
                    ""AffectedSideId"", 
                    ""CompensationThresholdYellow"", 
                    ""YellowCompensationUsesGlobal"", 
                    ""CompensationThresholdRed"", 
                    ""RedCompensationUsesGlobal"", 
                    ""ShowLogs""
                )
                SELECT 
                    u.""Id"",
                    u.""TherapistId"",
                    3,
                    COALESCE(gs.""GlobalCompensationThresholdYellow"", 20),
                    true,
                    COALESCE(gs.""GlobalCompensationThresholdRed"",40),
                    true,
                    false
                FROM ""AspNetUsers"" u
                LEFT JOIN ""GlobalSettings"" gs ON u.""TherapistId"" = gs.""TherapistId""
                WHERE u.""Id"" NOT IN (SELECT ""UserId"" FROM ""PatientSettings"")
                AND u.""TherapistId"" IS NOT NULL
            ");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM ""PatientSettings""
                WHERE ""TherapistId"" IS NOT NULL
            ");

            migrationBuilder.Sql(@"
                DELETE FROM ""GlobalSettings""
                WHERE ""TherapistId"" IN (
                    SELECT DISTINCT ""TherapistId"" 
                    FROM ""AspNetUsers""
                    WHERE ""TherapistId"" IS NOT NULL
                )
            ");
        }
    }
}
