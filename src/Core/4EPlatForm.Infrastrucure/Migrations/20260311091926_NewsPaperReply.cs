using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class NewsPaperReply : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NewsPaperReplies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MainCaseNewsPaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReplyCaseNewsPaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsPaperReplies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NewsPaperReplies_CaseNewsPapers_MainCaseNewsPaperId",
                        column: x => x.MainCaseNewsPaperId,
                        principalTable: "CaseNewsPapers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NewsPaperReplies_CaseNewsPapers_ReplyCaseNewsPaperId",
                        column: x => x.ReplyCaseNewsPaperId,
                        principalTable: "CaseNewsPapers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_NewsPaperReplies_MainCaseNewsPaperId",
                table: "NewsPaperReplies",
                column: "MainCaseNewsPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_NewsPaperReplies_ReplyCaseNewsPaperId",
                table: "NewsPaperReplies",
                column: "ReplyCaseNewsPaperId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NewsPaperReplies");
        }
    }
}
