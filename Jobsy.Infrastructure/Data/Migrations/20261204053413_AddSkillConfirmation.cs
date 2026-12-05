using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSkillConfirmation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SkillConfirmationEnabled",
                table: "PlatformFeatureSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "PassportSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Label = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    TestName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    HiddenFromEmployers = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PassportSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PassportSkills_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SkillConfirmationRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferentName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ReferentEmail = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    SuggestedRole = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    CandidateSendConsentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CandidateProfileConsentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConsentVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Reminder1SentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Reminder2SentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Reminder3SentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Reminder4SentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TwoWeekNoticeSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClosesAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillConfirmationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillConfirmationRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SkillConfirmationAnswers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    PassportSkillId = table.Column<Guid>(type: "uuid", nullable: false),
                    Choice = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Comment = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    RoleText = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ConfirmerTruthConsentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConfirmerProcessingConsentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ValidUntilUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    HiddenFromEmployers = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillConfirmationAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillConfirmationAnswers_PassportSkills_PassportSkillId",
                        column: x => x.PassportSkillId,
                        principalTable: "PassportSkills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SkillConfirmationAnswers_SkillConfirmationRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "SkillConfirmationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SkillConfirmationRequestSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    PassportSkillId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillConfirmationRequestSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillConfirmationRequestSkills_PassportSkills_PassportSkill~",
                        column: x => x.PassportSkillId,
                        principalTable: "PassportSkills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SkillConfirmationRequestSkills_SkillConfirmationRequests_Re~",
                        column: x => x.RequestId,
                        principalTable: "SkillConfirmationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SkillConfirmationTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillConfirmationTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillConfirmationTokens_SkillConfirmationRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "SkillConfirmationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PassportSkills_UserId",
                table: "PassportSkills",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationAnswers_PassportSkillId",
                table: "SkillConfirmationAnswers",
                column: "PassportSkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationAnswers_RequestId_PassportSkillId",
                table: "SkillConfirmationAnswers",
                columns: new[] { "RequestId", "PassportSkillId" });

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationRequests_UserId",
                table: "SkillConfirmationRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationRequestSkills_PassportSkillId",
                table: "SkillConfirmationRequestSkills",
                column: "PassportSkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationRequestSkills_RequestId",
                table: "SkillConfirmationRequestSkills",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationTokens_RequestId",
                table: "SkillConfirmationTokens",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillConfirmationTokens_TokenHash",
                table: "SkillConfirmationTokens",
                column: "TokenHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SkillConfirmationAnswers");

            migrationBuilder.DropTable(
                name: "SkillConfirmationRequestSkills");

            migrationBuilder.DropTable(
                name: "SkillConfirmationTokens");

            migrationBuilder.DropTable(
                name: "PassportSkills");

            migrationBuilder.DropTable(
                name: "SkillConfirmationRequests");

            migrationBuilder.DropColumn(
                name: "SkillConfirmationEnabled",
                table: "PlatformFeatureSettings");
        }
    }
}
