using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCaseAndSessionReportAndRegulartoryDuratuion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "SessionReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "regulatoryDurationType",
                table: "RegulatoryDuration",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FromRegulatoryDuration",
                table: "Cases",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RegulatoryDurationId",
                table: "Cases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToRegulatoryDuration",
                table: "Cases",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cases_RegulatoryDurationId",
                table: "Cases",
                column: "RegulatoryDurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_RegulatoryDuration_RegulatoryDurationId",
                table: "Cases",
                column: "RegulatoryDurationId",
                principalTable: "RegulatoryDuration",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cases_RegulatoryDuration_RegulatoryDurationId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_RegulatoryDurationId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "SessionReports");

            migrationBuilder.DropColumn(
                name: "regulatoryDurationType",
                table: "RegulatoryDuration");

            migrationBuilder.DropColumn(
                name: "FromRegulatoryDuration",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "RegulatoryDurationId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "ToRegulatoryDuration",
                table: "Cases");
        }
    }
}
