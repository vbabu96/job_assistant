using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobAssistantApi.Migrations
{
    /// <inheritdoc />
    public partial class AddRewrittenSections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RewrittenSections",
                table: "ResumeAnalyses",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "RewrittenSection",
                columns: table => new
                {
                    Original = table.Column<string>(type: "TEXT", nullable: false),
                    Rewritten = table.Column<string>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RewrittenSection");

            migrationBuilder.DropColumn(
                name: "RewrittenSections",
                table: "ResumeAnalyses");
        }
    }
}
