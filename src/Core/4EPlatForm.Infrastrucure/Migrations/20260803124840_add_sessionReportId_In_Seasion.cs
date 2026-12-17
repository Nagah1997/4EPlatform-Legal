using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class add_sessionReportId_In_Seasion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OldSessionReportId",
                table: "CaseStageSessions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaseStageSessions_OldSessionReportId",
                table: "CaseStageSessions",
                column: "OldSessionReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStageSessions_SessionReports_OldSessionReportId",
                table: "CaseStageSessions",
                column: "OldSessionReportId",
                principalTable: "SessionReports",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseStageSessions_SessionReports_OldSessionReportId",
                table: "CaseStageSessions");

            migrationBuilder.DropIndex(
                name: "IX_CaseStageSessions_OldSessionReportId",
                table: "CaseStageSessions");

            migrationBuilder.DropColumn(
                name: "OldSessionReportId",
                table: "CaseStageSessions");
        }
    }
}
