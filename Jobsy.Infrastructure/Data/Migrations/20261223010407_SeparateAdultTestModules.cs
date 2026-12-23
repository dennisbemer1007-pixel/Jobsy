using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeparateAdultTestModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "TestsV2Enabled",
                table: "PlatformFeatureSettings",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.Sql("""UPDATE "PlatformFeatureSettings" SET "TestsV2Enabled" = TRUE;""");

            migrationBuilder.AddColumn<string>(
                name: "ModuleScoresJson",
                table: "CandidateValuesProfiles",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleScoresJson",
                table: "CandidateCulturePersonalityProfiles",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleScoresJson",
                table: "CandidateCompetencies",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleScoresJson",
                table: "CandidateCareerInterests",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CandidatePersonalityProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    AnswersJson = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ModuleScoresJson = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    QuickScanVersion = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidatePersonalityProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CandidatePersonalityProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PsychometricResponses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Module = table.Column<int>(type: "integer", nullable: false),
                    TestVersion = table.Column<int>(type: "integer", nullable: false),
                    IsStandardLength = table.Column<bool>(type: "boolean", nullable: false),
                    ItemId = table.Column<int>(type: "integer", nullable: false),
                    Response = table.Column<int>(type: "integer", nullable: false),
                    AgeBand = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    RecordedWeek = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PsychometricResponses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CandidatePersonalityProfiles_UserId",
                table: "CandidatePersonalityProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PsychometricResponses_Module_TestVersion_IsStandardLength_I~",
                table: "PsychometricResponses",
                columns: new[] { "Module", "TestVersion", "IsStandardLength", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_PsychometricResponses_SessionHash_ItemId",
                table: "PsychometricResponses",
                columns: new[] { "SessionHash", "ItemId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CandidatePersonalityProfiles");

            migrationBuilder.DropTable(
                name: "PsychometricResponses");

            migrationBuilder.DropColumn(
                name: "ModuleScoresJson",
                table: "CandidateValuesProfiles");

            migrationBuilder.DropColumn(
                name: "ModuleScoresJson",
                table: "CandidateCulturePersonalityProfiles");

            migrationBuilder.DropColumn(
                name: "ModuleScoresJson",
                table: "CandidateCompetencies");

            migrationBuilder.DropColumn(
                name: "ModuleScoresJson",
                table: "CandidateCareerInterests");

            migrationBuilder.AlterColumn<bool>(
                name: "TestsV2Enabled",
                table: "PlatformFeatureSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);
        }
    }
}
