using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPublishDateToChapter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PublishDate",
                table: "Chapters",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublishDate",
                table: "Chapters");
        }
    }
}
