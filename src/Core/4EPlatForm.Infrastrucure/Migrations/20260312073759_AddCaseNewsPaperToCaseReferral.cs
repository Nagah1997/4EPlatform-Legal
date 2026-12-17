using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class AddCaseNewsPaperToCaseReferral : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CaseNewsPaperID",
                table: "CaseReferrals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CommentPreviosType",
                table: "CaseNewsPaperComments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CaseReferrals_CaseNewsPaperID",
                table: "CaseReferrals",
                column: "CaseNewsPaperID");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseReferrals_CaseNewsPapers_CaseNewsPaperID",
                table: "CaseReferrals",
                column: "CaseNewsPaperID",
                principalTable: "CaseNewsPapers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseReferrals_CaseNewsPapers_CaseNewsPaperID",
                table: "CaseReferrals");

            migrationBuilder.DropIndex(
                name: "IX_CaseReferrals_CaseNewsPaperID",
                table: "CaseReferrals");

            migrationBuilder.DropColumn(
                name: "CaseNewsPaperID",
                table: "CaseReferrals");

            migrationBuilder.DropColumn(
                name: "CommentPreviosType",
                table: "CaseNewsPaperComments");
        }
    }
}
