using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class CaseHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FromMemberType",
                table: "Histories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Histories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ToTeamMemberId",
                table: "Histories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Histories_ToTeamMemberId",
                table: "Histories",
                column: "ToTeamMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Histories_CaseTeamMembers_ToTeamMemberId",
                table: "Histories",
                column: "ToTeamMemberId",
                principalTable: "CaseTeamMembers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Histories_CaseTeamMembers_ToTeamMemberId",
                table: "Histories");

            migrationBuilder.DropIndex(
                name: "IX_Histories_ToTeamMemberId",
                table: "Histories");

            migrationBuilder.DropColumn(
                name: "FromMemberType",
                table: "Histories");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "Histories");

            migrationBuilder.DropColumn(
                name: "ToTeamMemberId",
                table: "Histories");
        }
    }
}
