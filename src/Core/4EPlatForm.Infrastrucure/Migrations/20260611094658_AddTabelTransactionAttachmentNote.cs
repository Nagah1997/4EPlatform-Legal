using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class AddTabelTransactionAttachmentNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TransactionAttachmentNoteId",
                table: "AttachmentCases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TransactionAttachmentNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseAttachmentType = table.Column<int>(type: "int", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionAttachmentNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionAttachmentNotes_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttachmentCases_TransactionAttachmentNoteId",
                table: "AttachmentCases",
                column: "TransactionAttachmentNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionAttachmentNotes_CaseId",
                table: "TransactionAttachmentNotes",
                column: "CaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttachmentCases_TransactionAttachmentNotes_TransactionAttachmentNoteId",
                table: "AttachmentCases",
                column: "TransactionAttachmentNoteId",
                principalTable: "TransactionAttachmentNotes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttachmentCases_TransactionAttachmentNotes_TransactionAttachmentNoteId",
                table: "AttachmentCases");

            migrationBuilder.DropTable(
                name: "TransactionAttachmentNotes");

            migrationBuilder.DropIndex(
                name: "IX_AttachmentCases_TransactionAttachmentNoteId",
                table: "AttachmentCases");

            migrationBuilder.DropColumn(
                name: "TransactionAttachmentNoteId",
                table: "AttachmentCases");
        }
    }
}
