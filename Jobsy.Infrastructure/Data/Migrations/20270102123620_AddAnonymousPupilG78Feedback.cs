using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAnonymousPupilG78Feedback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FeedbackGegeven",
                table: "PupilCodes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AnonymousPupilFeedbacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SchoolId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsoYear = table.Column<int>(type: "integer", nullable: false),
                    IsoWeek = table.Column<int>(type: "integer", nullable: false),
                    OverallFun = table.Column<int>(type: "integer", nullable: true),
                    Length = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    Recognition = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnonymousPupilFeedbacks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnonymousPupilFeedbackTips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SchoolId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsoYear = table.Column<int>(type: "integer", nullable: false),
                    IsoWeek = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnonymousPupilFeedbackTips", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnonymousPupilFeedbackParts",
                columns: table => new
                {
                    FeedbackId = table.Column<Guid>(type: "uuid", nullable: false),
                    PartKey = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Fun = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    Difficult = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnonymousPupilFeedbackParts", x => new { x.FeedbackId, x.PartKey });
                    table.ForeignKey(
                        name: "FK_AnonymousPupilFeedbackParts_AnonymousPupilFeedbacks_Feedbac~",
                        column: x => x.FeedbackId,
                        principalTable: "AnonymousPupilFeedbacks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnonymousPupilFeedbacks_SchoolId_IsoYear_IsoWeek",
                table: "AnonymousPupilFeedbacks",
                columns: new[] { "SchoolId", "IsoYear", "IsoWeek" });

            migrationBuilder.CreateIndex(
                name: "IX_AnonymousPupilFeedbacks_TestVersion",
                table: "AnonymousPupilFeedbacks",
                column: "TestVersion");

            migrationBuilder.CreateIndex(
                name: "IX_AnonymousPupilFeedbackTips_SchoolId_IsoYear_IsoWeek",
                table: "AnonymousPupilFeedbackTips",
                columns: new[] { "SchoolId", "IsoYear", "IsoWeek" });

            migrationBuilder.CreateIndex(
                name: "IX_AnonymousPupilFeedbackTips_TestVersion",
                table: "AnonymousPupilFeedbackTips",
                column: "TestVersion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnonymousPupilFeedbackParts");

            migrationBuilder.DropTable(
                name: "AnonymousPupilFeedbackTips");

            migrationBuilder.DropTable(
                name: "AnonymousPupilFeedbacks");

            migrationBuilder.DropColumn(
                name: "FeedbackGegeven",
                table: "PupilCodes");
        }
    }
}
