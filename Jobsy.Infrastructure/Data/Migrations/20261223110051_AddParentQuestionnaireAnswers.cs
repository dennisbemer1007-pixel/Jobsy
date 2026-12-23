using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddParentQuestionnaireAnswers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The seeder may add this column before the migrations run.
            migrationBuilder.Sql(PlatformFeatureSchemaIdempotentSql.EnsureParentQuestionnaireEnabled);

            migrationBuilder.CreateTable(
                name: "PupilParentObserverAnswers",
                columns: table => new
                {
                    PupilCodeId = table.Column<Guid>(type: "uuid", nullable: false),
                    AnswersJson = table.Column<string>(type: "text", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ParentCodeVersion = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PupilParentObserverAnswers", x => x.PupilCodeId);
                    table.ForeignKey(
                        name: "FK_PupilParentObserverAnswers_PupilCodes_PupilCodeId",
                        column: x => x.PupilCodeId,
                        principalTable: "PupilCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PupilParentObserverAnswers");

            migrationBuilder.DropColumn(
                name: "ParentQuestionnaireEnabled",
                table: "PlatformFeatureSettings");
        }
    }
}
