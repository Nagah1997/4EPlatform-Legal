using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class CaseNewsPaperDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaseNewsPaperDepartment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentIdentity = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseNewsPaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseNewsPaperDepartment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNewsPaperDepartment_CaseNewsPapers_CaseNewsPaperId",
                        column: x => x.CaseNewsPaperId,
                        principalTable: "CaseNewsPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseNewsPaperField",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FieldValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FiledIdentity = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FieldsType = table.Column<int>(type: "int", nullable: false),
                    CaseNewsPaperDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseNewsPaperField", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNewsPaperField_CaseNewsPaperDepartment_CaseNewsPaperDepartmentId",
                        column: x => x.CaseNewsPaperDepartmentId,
                        principalTable: "CaseNewsPaperDepartment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPaperDepartment_CaseNewsPaperId",
                table: "CaseNewsPaperDepartment",
                column: "CaseNewsPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPaperField_CaseNewsPaperDepartmentId",
                table: "CaseNewsPaperField",
                column: "CaseNewsPaperDepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaseNewsPaperField");

            migrationBuilder.DropTable(
                name: "CaseNewsPaperDepartment");
        }
    }
}
