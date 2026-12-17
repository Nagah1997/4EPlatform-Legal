using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class addNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JudgementName",
                table: "CaseStageSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishedDate",
                table: "CaseStages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "CaseNewsPapers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "CaseNewsPapers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JudgementName",
                table: "CaseStageSessions");

            migrationBuilder.DropColumn(
                name: "FinishedDate",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "CaseNewsPapers");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "CaseNewsPapers");
        }
    }
}
