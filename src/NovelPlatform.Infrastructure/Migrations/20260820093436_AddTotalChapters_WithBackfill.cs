using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTotalChapters_WithBackfill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalChapters",
                table: "Novels",
                type: "int",
                nullable: false,
                defaultValue: 0);
            migrationBuilder.Sql(@"
            UPDATE Novels n
            SET TotalChapters = (
                SELECT COUNT(*) 
                FROM Chapters c 
                WHERE c.NovelId = n.Id AND c.Status = 1)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalChapters",
                table: "Novels");
        }
    }
}
