using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class caseStageLKCaseStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseStages_LkCaseStatuses_CaseStatusId",
                table: "CaseStages");

            migrationBuilder.RenameColumn(
                name: "CaseStatusId",
                table: "CaseStages",
                newName: "LkCaseStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_CaseStages_CaseStatusId",
                table: "CaseStages",
                newName: "IX_CaseStages_LkCaseStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStages_LkCaseStatuses_LkCaseStatusId",
                table: "CaseStages",
                column: "LkCaseStatusId",
                principalTable: "LkCaseStatuses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseStages_LkCaseStatuses_LkCaseStatusId",
                table: "CaseStages");

            migrationBuilder.RenameColumn(
                name: "LkCaseStatusId",
                table: "CaseStages",
                newName: "CaseStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_CaseStages_LkCaseStatusId",
                table: "CaseStages",
                newName: "IX_CaseStages_CaseStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStages_LkCaseStatuses_CaseStatusId",
                table: "CaseStages",
                column: "CaseStatusId",
                principalTable: "LkCaseStatuses",
                principalColumn: "Id");
        }
    }
}
