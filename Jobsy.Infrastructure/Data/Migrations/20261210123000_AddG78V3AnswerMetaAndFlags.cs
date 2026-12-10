using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class AddG78V3AnswerMetaAndFlags : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            ALTER TABLE "PupilProgresses" ADD COLUMN IF NOT EXISTS "AnswerMetaJson" text;
            ALTER TABLE "PupilProgresses" ADD COLUMN IF NOT EXISTS "G78V3FlowJson" text;
            ALTER TABLE "PupilResults" ADD COLUMN IF NOT EXISTS "ConsistencyFlagsJson" text;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            ALTER TABLE "PupilProgresses" DROP COLUMN IF EXISTS "AnswerMetaJson";
            ALTER TABLE "PupilProgresses" DROP COLUMN IF EXISTS "G78V3FlowJson";
            ALTER TABLE "PupilResults" DROP COLUMN IF EXISTS "ConsistencyFlagsJson";
            """);
    }
}