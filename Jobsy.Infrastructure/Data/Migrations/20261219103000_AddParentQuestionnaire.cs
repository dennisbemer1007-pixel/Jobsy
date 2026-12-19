using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobsy.Infrastructure.Data.Migrations;

/// <inheritdoc />
[DbContext(typeof(JobsyDbContext))]
[Migration("20261219103000_AddParentQuestionnaire")]
public partial class AddParentQuestionnaire : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(PlatformFeatureSchemaIdempotentSql.EnsureParentQuestionnaireSchema);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PupilParentQuestionnaires");

        migrationBuilder.DropColumn(
            name: "ParentQuestionnaireEnabled",
            table: "PlatformFeatureSettings");
    }
}
