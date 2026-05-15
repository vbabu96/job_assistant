using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobAssistantApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveJobDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobDescription",
                table: "ResumeAnalyses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobDescription",
                table: "ResumeAnalyses",
                type: "TEXT",
                nullable: true);
        }
    }
}
