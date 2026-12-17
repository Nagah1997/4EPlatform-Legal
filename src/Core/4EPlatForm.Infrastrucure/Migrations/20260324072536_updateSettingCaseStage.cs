using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class updateSettingCaseStage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SettingCaseStages_RegulatoryDuration_RegulatoryDurationId",
                table: "SettingCaseStages");

            migrationBuilder.DropIndex(
                name: "IX_SettingCaseStages_RegulatoryDurationId",
                table: "SettingCaseStages");

            migrationBuilder.DropColumn(
                name: "CaseResult",
                table: "SettingCaseStages");

            migrationBuilder.DropColumn(
                name: "IsPeroidFinsh",
                table: "SettingCaseStages");

            migrationBuilder.DropColumn(
                name: "JudmentStatus",
                table: "SettingCaseStages");

            migrationBuilder.DropColumn(
                name: "RegulatoryDurationId",
                table: "SettingCaseStages");

            migrationBuilder.DropColumn(
                name: "SessionResult",
                table: "SettingCaseStages");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CaseResult",
                table: "SettingCaseStages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPeroidFinsh",
                table: "SettingCaseStages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "JudmentStatus",
                table: "SettingCaseStages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RegulatoryDurationId",
                table: "SettingCaseStages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionResult",
                table: "SettingCaseStages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SettingCaseStages_RegulatoryDurationId",
                table: "SettingCaseStages",
                column: "RegulatoryDurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_SettingCaseStages_RegulatoryDuration_RegulatoryDurationId",
                table: "SettingCaseStages",
                column: "RegulatoryDurationId",
                principalTable: "RegulatoryDuration",
                principalColumn: "Id");
        }
    }
}
