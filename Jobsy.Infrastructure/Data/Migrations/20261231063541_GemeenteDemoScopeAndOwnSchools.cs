using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class GemeenteDemoScopeAndOwnSchools : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DemoMunicipalityId",
                table: "Vacancies",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DemoMunicipalityId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CreatedByMunicipality",
                table: "MunicipalitySchoolLinks",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DemoMunicipalityId",
                table: "Vacancies");

            migrationBuilder.DropColumn(
                name: "DemoMunicipalityId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedByMunicipality",
                table: "MunicipalitySchoolLinks");
        }
    }
}
