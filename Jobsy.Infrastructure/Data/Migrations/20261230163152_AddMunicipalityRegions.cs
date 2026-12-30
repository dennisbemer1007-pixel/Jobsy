using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMunicipalityRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MunicipalitySchoolLinks_SchoolId",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.AddColumn<string>(
                name: "SchoolKindLabel",
                table: "MunicipalitySchoolLinks",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MunicipalityRegions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MunicipalityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MunicipalityRegions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MunicipalityRegions_Municipalities_MunicipalityId",
                        column: x => x.MunicipalityId,
                        principalTable: "Municipalities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MunicipalityRegionPlaces",
                columns: table => new
                {
                    RegionId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlaceName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MunicipalityRegionPlaces", x => new { x.RegionId, x.PlaceName });
                    table.ForeignKey(
                        name: "FK_MunicipalityRegionPlaces_MunicipalityRegions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "MunicipalityRegions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MunicipalitySchoolLinks_SchoolId",
                table: "MunicipalitySchoolLinks",
                column: "SchoolId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MunicipalityRegions_MunicipalityId",
                table: "MunicipalityRegions",
                column: "MunicipalityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MunicipalityRegionPlaces");

            migrationBuilder.DropTable(
                name: "MunicipalityRegions");

            migrationBuilder.DropIndex(
                name: "IX_MunicipalitySchoolLinks_SchoolId",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.DropColumn(
                name: "SchoolKindLabel",
                table: "MunicipalitySchoolLinks");

            migrationBuilder.CreateIndex(
                name: "IX_MunicipalitySchoolLinks_SchoolId",
                table: "MunicipalitySchoolLinks",
                column: "SchoolId");
        }
    }
}
