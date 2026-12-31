using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddZeelandDemoRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DemoMunicipalityId",
                table: "VacancyClicks",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DemoMunicipalityId",
                table: "Schools",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DemoSeedVersion",
                table: "Municipalities",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DemoMunicipalityId",
                table: "Applications",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schools_DemoMunicipalityId",
                table: "Schools",
                column: "DemoMunicipalityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schools_DemoMunicipalityId",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "DemoMunicipalityId",
                table: "VacancyClicks");

            migrationBuilder.DropColumn(
                name: "DemoMunicipalityId",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "DemoSeedVersion",
                table: "Municipalities");

            migrationBuilder.DropColumn(
                name: "DemoMunicipalityId",
                table: "Applications");
        }
    }
}
