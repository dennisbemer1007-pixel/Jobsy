using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPupilParentCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ParentCodeHash",
                table: "PupilCodes",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentCodeProtected",
                table: "PupilCodes",
                type: "character varying(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ParentCodeStripPrintedAtUtc",
                table: "PupilCodes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentCodeVersion",
                table: "PupilCodes",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParentCodeHash",
                table: "PupilCodes");

            migrationBuilder.DropColumn(
                name: "ParentCodeProtected",
                table: "PupilCodes");

            migrationBuilder.DropColumn(
                name: "ParentCodeStripPrintedAtUtc",
                table: "PupilCodes");

            migrationBuilder.DropColumn(
                name: "ParentCodeVersion",
                table: "PupilCodes");
        }
    }
}
