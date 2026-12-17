using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class SettingCaseStage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SettingCaseStages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FormCaseStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ToCaseStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FormPleadingStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ToPleadingStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegulatoryDurationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsNewsPaperSatuts = table.Column<bool>(type: "bit", nullable: false),
                    SessionResult = table.Column<int>(type: "int", nullable: false),
                    CaseResult = table.Column<int>(type: "int", nullable: true),
                    JudmentStatus = table.Column<int>(type: "int", nullable: true),
                    IsPeroidFinsh = table.Column<bool>(type: "bit", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingCaseStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SettingCaseStages_LkCaseStatuses_FormCaseStatusId",
                        column: x => x.FormCaseStatusId,
                        principalTable: "LkCaseStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SettingCaseStages_LkCaseStatuses_ToCaseStatusId",
                        column: x => x.ToCaseStatusId,
                        principalTable: "LkCaseStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SettingCaseStages_PleadingStages_FormPleadingStageId",
                        column: x => x.FormPleadingStageId,
                        principalTable: "PleadingStages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SettingCaseStages_PleadingStages_ToPleadingStageId",
                        column: x => x.ToPleadingStageId,
                        principalTable: "PleadingStages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SettingCaseStages_RegulatoryDuration_RegulatoryDurationId",
                        column: x => x.RegulatoryDurationId,
                        principalTable: "RegulatoryDuration",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SettingCaseStages_FormCaseStatusId",
                table: "SettingCaseStages",
                column: "FormCaseStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingCaseStages_FormPleadingStageId",
                table: "SettingCaseStages",
                column: "FormPleadingStageId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingCaseStages_RegulatoryDurationId",
                table: "SettingCaseStages",
                column: "RegulatoryDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingCaseStages_ToCaseStatusId",
                table: "SettingCaseStages",
                column: "ToCaseStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SettingCaseStages_ToPleadingStageId",
                table: "SettingCaseStages",
                column: "ToPleadingStageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SettingCaseStages");
        }
    }
}
