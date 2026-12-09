using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPersonalDataAccessLogSchoolScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SchoolClassId",
                table: "PersonalDataAccessLogs",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolId",
                table: "PersonalDataAccessLogs",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataAccessLogs_SchoolClassId",
                table: "PersonalDataAccessLogs",
                column: "SchoolClassId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataAccessLogs_SchoolId",
                table: "PersonalDataAccessLogs",
                column: "SchoolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonalDataAccessLogs_SchoolClassId",
                table: "PersonalDataAccessLogs");

            migrationBuilder.DropIndex(
                name: "IX_PersonalDataAccessLogs_SchoolId",
                table: "PersonalDataAccessLogs");

            migrationBuilder.DropColumn(
                name: "SchoolClassId",
                table: "PersonalDataAccessLogs");

            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "PersonalDataAccessLogs");
        }
    }
}
