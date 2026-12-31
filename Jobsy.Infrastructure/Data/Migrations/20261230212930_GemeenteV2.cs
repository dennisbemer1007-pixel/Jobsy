using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class GemeenteV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompetencyGrowCountsJson",
                table: "SchoolYearAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CompetencyScoredCount",
                table: "SchoolYearAggregates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CompetencyStrongCountsJson",
                table: "SchoolYearAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompletedPerMonthJson",
                table: "SchoolYearAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubjectLikeCountsJson",
                table: "SchoolYearAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SubjectScoredCount",
                table: "SchoolYearAggregates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CompetencyGrowCountsJson",
                table: "SchoolClassAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CompetencyScoredCount",
                table: "SchoolClassAggregates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CompetencyStrongCountsJson",
                table: "SchoolClassAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompletedPerMonthJson",
                table: "SchoolClassAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubjectLikeCountsJson",
                table: "SchoolClassAggregates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SubjectScoredCount",
                table: "SchoolClassAggregates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConsentDecidedAtUtc",
                table: "MunicipalitySchoolLinks",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConsentDecidedByUserId",
                table: "MunicipalitySchoolLinks",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConsentStatus",
                table: "MunicipalitySchoolLinks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ConsentTextVersion",
                table: "MunicipalitySchoolLinks",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DirectorEmail",
                table: "MunicipalitySchoolLinks",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DirectorName",
                table: "MunicipalitySchoolLinks",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvitedAtUtc",
                table: "MunicipalitySchoolLinks",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlaceName",
                table: "MunicipalitySchoolLinks",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RegionId",
                table: "MunicipalitySchoolLinks",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "MunicipalityRegionPlaces",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "MunicipalityRegionPlaces",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HrContactEmail",
                table: "Municipalities",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KernMaxDistanceKm",
                table: "Municipalities",
                type: "integer",
                nullable: false,
                defaultValue: 8);

            migrationBuilder.AddColumn<string>(
                name: "OpportunityDreamJobKeysJson",
                table: "Municipalities",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.CreateTable(
                name: "MunicipalitySchoolConsentEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MunicipalityId = table.Column<Guid>(type: "uuid", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uuid", nullable: false),
                    Decision = table.Column<int>(type: "integer", nullable: false),
                    DecidedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TextVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    AtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MunicipalitySchoolConsentEvents", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MunicipalitySchoolConsentEvents_SchoolId_AtUtc",
                table: "MunicipalitySchoolConsentEvents",
                columns: new[] { "SchoolId", "AtUtc" });

            // Sharing now requires the school's own recorded opt-in; earlier admin-set flags no longer count.
            migrationBuilder.Sql("UPDATE \"MunicipalitySchoolLinks\" SET \"ShareStatisticsWithMunicipality\" = FALSE;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MunicipalitySchoolConsentEvents");

            migrationBuilder.DropColumn(
                name: "CompetencyGrowCountsJson",
                table: "SchoolYearAggregates");

            migrationBuilder.DropColumn(
                name: "CompetencyScoredCount",
                table: "SchoolYearAggregates");

            migrationBuilder.DropColumn(
                name: "CompetencyStrongCountsJson",
                table: "SchoolYearAggregates");

            migrationBuilder.DropColumn(
                name: "CompletedPerMonthJson",
                table: "SchoolYearAggregates");

            migrationBuilder.DropColumn(
                name: "SubjectLikeCountsJson",
                table: "SchoolYearAggregates");

            migrationBuilder.DropColumn(
                name: "SubjectScoredCount",
                table: "SchoolYearAggregates");

            migrationBuilder.DropColumn(
                name: "CompetencyGrowCountsJson",
                table: "SchoolClassAggregates");

            migrationBuilder.DropColumn(
                name: "CompetencyScoredCount",
                table: "SchoolClassAggregates");

            migrationBuilder.DropColumn(
                name: "CompetencyStrongCountsJson",
                table: "SchoolClassAggregates");

            migrationBuilder.DropColumn(
                name: "CompletedPerMonthJson",
                table: "SchoolClassAggregates");

            migrationBuilder.DropColumn(
                name: "SubjectLikeCountsJson",
                table: "SchoolClassAggregates");

            migrationBuilder.DropColumn(
                name: "SubjectScoredCount",
                table: "SchoolClassAggregates");

            migrationBuilder.DropColumn(
                name: "ConsentDecidedAtUtc",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "ConsentDecidedByUserId",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "ConsentStatus",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "ConsentTextVersion",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "DirectorEmail",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "DirectorName",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "InvitedAtUtc",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "PlaceName",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "MunicipalityRegionPlaces");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "MunicipalityRegionPlaces");

            migrationBuilder.DropColumn(
                name: "HrContactEmail",
                table: "Municipalities");

            migrationBuilder.DropColumn(
                name: "KernMaxDistanceKm",
                table: "Municipalities");

            migrationBuilder.DropColumn(
                name: "OpportunityDreamJobKeysJson",
                table: "Municipalities");
        }
    }
}
