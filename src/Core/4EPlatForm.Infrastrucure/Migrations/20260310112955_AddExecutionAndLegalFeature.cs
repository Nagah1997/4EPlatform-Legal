using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class AddExecutionAndLegalFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsExecution",
                table: "PleadingStages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "CaseNewsPaperId",
                table: "Histories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StageTeamMemberType",
                table: "CaseTeamMembers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CaseStageType",
                table: "CaseStages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExectionDocument",
                table: "CaseStages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsExecution",
                table: "CaseStages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "JudgmentNumber",
                table: "CaseStages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentCaseStageId",
                table: "CaseStages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RegulatoryDurationId",
                table: "CaseStages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CaseStageSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    DateExchangeMemo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sessionStatus = table.Column<int>(type: "int", nullable: false),
                    CaseStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceType = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseStageSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseStageSessions_CaseStages_CaseStageId",
                        column: x => x.CaseStageId,
                        principalTable: "CaseStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExectionProccesses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExectionProccesses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegulatoryDuration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfDays = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_RegulatoryDuration", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CaseStageAttachment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LkAttachmentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LkSecretLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseStageSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseStageAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseStageAttachment_CaseStageSessions_CaseStageSessionId",
                        column: x => x.CaseStageSessionId,
                        principalTable: "CaseStageSessions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseStageAttachment_CaseStages_CaseStageId",
                        column: x => x.CaseStageId,
                        principalTable: "CaseStages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SessionReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsAttended = table.Column<bool>(type: "bit", nullable: false),
                    SessionResult = table.Column<int>(type: "int", nullable: false),
                    CaseResult = table.Column<int>(type: "int", nullable: true),
                    JudmentStatus = table.Column<int>(type: "int", nullable: true),
                    SummeryJudgmenType = table.Column<int>(type: "int", nullable: true),
                    JudgmentComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnCaseDuration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CaseStageSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessionReports_CaseStageSessions_CaseStageSessionId",
                        column: x => x.CaseStageSessionId,
                        principalTable: "CaseStageSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseNewsPapers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExecutionProccessId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    CaseNewsPaperType = table.Column<int>(type: "int", nullable: false),
                    CaseStatus = table.Column<int>(type: "int", nullable: false),
                    SourceType = table.Column<int>(type: "int", nullable: false),
                    CaseStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseTeamMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseStageSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseNewsPapers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNewsPapers_CaseStageSessions_CaseStageSessionId",
                        column: x => x.CaseStageSessionId,
                        principalTable: "CaseStageSessions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseNewsPapers_CaseStages_CaseStageId",
                        column: x => x.CaseStageId,
                        principalTable: "CaseStages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseNewsPapers_CaseTeamMembers_CaseTeamMemberId",
                        column: x => x.CaseTeamMemberId,
                        principalTable: "CaseTeamMembers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseNewsPapers_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseNewsPapers_ExectionProccesses_ExecutionProccessId",
                        column: x => x.ExecutionProccessId,
                        principalTable: "ExectionProccesses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SessionReportAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LkAttachmentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LkSecretLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SessionReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionReportAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessionReportAttachments_SessionReports_SessionReportId",
                        column: x => x.SessionReportId,
                        principalTable: "SessionReports",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CaseNewsPaperComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommentType = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_CaseNewsPaperComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNewsPaperComments_CaseNewsPapers_CaseNewsPaperId",
                        column: x => x.CaseNewsPaperId,
                        principalTable: "CaseNewsPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseNewsPaperDefenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseNewsPaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseNewsPaperDefenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseNewsPaperDefenses_CaseNewsPapers_CaseNewsPaperId",
                        column: x => x.CaseNewsPaperId,
                        principalTable: "CaseNewsPapers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CommentAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LkAttachmentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LkSecretLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseNewsPaperCommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentAttachments_CaseNewsPaperComments_CaseNewsPaperCommentId",
                        column: x => x.CaseNewsPaperCommentId,
                        principalTable: "CaseNewsPaperComments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CommentMentions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseTeamMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseNewsPaperCommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentMentions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentMentions_CaseNewsPaperComments_CaseNewsPaperCommentId",
                        column: x => x.CaseNewsPaperCommentId,
                        principalTable: "CaseNewsPaperComments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommentMentions_CaseTeamMembers_CaseTeamMemberId",
                        column: x => x.CaseTeamMemberId,
                        principalTable: "CaseTeamMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Histories_CaseNewsPaperId",
                table: "Histories",
                column: "CaseNewsPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStages_ParentCaseStageId",
                table: "CaseStages",
                column: "ParentCaseStageId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStages_RegulatoryDurationId",
                table: "CaseStages",
                column: "RegulatoryDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPaperComments_CaseNewsPaperId",
                table: "CaseNewsPaperComments",
                column: "CaseNewsPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPaperDefenses_CaseNewsPaperId",
                table: "CaseNewsPaperDefenses",
                column: "CaseNewsPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPapers_CaseId",
                table: "CaseNewsPapers",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPapers_CaseStageId",
                table: "CaseNewsPapers",
                column: "CaseStageId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPapers_CaseStageSessionId",
                table: "CaseNewsPapers",
                column: "CaseStageSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPapers_CaseTeamMemberId",
                table: "CaseNewsPapers",
                column: "CaseTeamMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseNewsPapers_ExecutionProccessId",
                table: "CaseNewsPapers",
                column: "ExecutionProccessId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStageAttachment_CaseStageId",
                table: "CaseStageAttachment",
                column: "CaseStageId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStageAttachment_CaseStageSessionId",
                table: "CaseStageAttachment",
                column: "CaseStageSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStageSessions_CaseStageId",
                table: "CaseStageSessions",
                column: "CaseStageId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentAttachments_CaseNewsPaperCommentId",
                table: "CommentAttachments",
                column: "CaseNewsPaperCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentMentions_CaseNewsPaperCommentId",
                table: "CommentMentions",
                column: "CaseNewsPaperCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentMentions_CaseTeamMemberId",
                table: "CommentMentions",
                column: "CaseTeamMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionReportAttachments_SessionReportId",
                table: "SessionReportAttachments",
                column: "SessionReportId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionReports_CaseStageSessionId",
                table: "SessionReports",
                column: "CaseStageSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStages_CaseStages_ParentCaseStageId",
                table: "CaseStages",
                column: "ParentCaseStageId",
                principalTable: "CaseStages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStages_RegulatoryDuration_RegulatoryDurationId",
                table: "CaseStages",
                column: "RegulatoryDurationId",
                principalTable: "RegulatoryDuration",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Histories_CaseNewsPapers_CaseNewsPaperId",
                table: "Histories",
                column: "CaseNewsPaperId",
                principalTable: "CaseNewsPapers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseStages_CaseStages_ParentCaseStageId",
                table: "CaseStages");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseStages_RegulatoryDuration_RegulatoryDurationId",
                table: "CaseStages");

            migrationBuilder.DropForeignKey(
                name: "FK_Histories_CaseNewsPapers_CaseNewsPaperId",
                table: "Histories");

            migrationBuilder.DropTable(
                name: "CaseNewsPaperDefenses");

            migrationBuilder.DropTable(
                name: "CaseStageAttachment");

            migrationBuilder.DropTable(
                name: "CommentAttachments");

            migrationBuilder.DropTable(
                name: "CommentMentions");

            migrationBuilder.DropTable(
                name: "RegulatoryDuration");

            migrationBuilder.DropTable(
                name: "SessionReportAttachments");

            migrationBuilder.DropTable(
                name: "CaseNewsPaperComments");

            migrationBuilder.DropTable(
                name: "SessionReports");

            migrationBuilder.DropTable(
                name: "CaseNewsPapers");

            migrationBuilder.DropTable(
                name: "CaseStageSessions");

            migrationBuilder.DropTable(
                name: "ExectionProccesses");

            migrationBuilder.DropIndex(
                name: "IX_Histories_CaseNewsPaperId",
                table: "Histories");

            migrationBuilder.DropIndex(
                name: "IX_CaseStages_ParentCaseStageId",
                table: "CaseStages");

            migrationBuilder.DropIndex(
                name: "IX_CaseStages_RegulatoryDurationId",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "IsExecution",
                table: "PleadingStages");

            migrationBuilder.DropColumn(
                name: "CaseNewsPaperId",
                table: "Histories");

            migrationBuilder.DropColumn(
                name: "StageTeamMemberType",
                table: "CaseTeamMembers");

            migrationBuilder.DropColumn(
                name: "CaseStageType",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "ExectionDocument",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "IsExecution",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "JudgmentNumber",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "ParentCaseStageId",
                table: "CaseStages");

            migrationBuilder.DropColumn(
                name: "RegulatoryDurationId",
                table: "CaseStages");
        }
    }
}
