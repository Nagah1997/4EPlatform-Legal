using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class edit_sessionReportId_In_Seasion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CaseStageSessions_OldSessionReportId",
                table: "CaseStageSessions");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStageSessions_OldSessionReportId",
                table: "CaseStageSessions",
                column: "OldSessionReportId",
                unique: true,
                filter: "[OldSessionReportId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CaseStageSessions_OldSessionReportId",
                table: "CaseStageSessions");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStageSessions_OldSessionReportId",
                table: "CaseStageSessions",
                column: "OldSessionReportId");
        }
    }
}
