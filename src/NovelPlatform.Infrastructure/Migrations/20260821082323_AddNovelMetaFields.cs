using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNovelMetaFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LatestChapterDate",
                table: "Novels",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LatestChapterNumber",
                table: "Novels",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LatestChapterTitle",
                table: "Novels",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Novels",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Novels",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalBookmarks",
                table: "Novels",
                type: "int",
                nullable: false,
                defaultValue: 0);
            migrationBuilder.Sql(@"
            UPDATE Novels n
            SET TotalBookmarks = (
                SELECT COUNT(*) FROM NovelBookmarks b WHERE b.NovelId = n.Id
            )
        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LatestChapterDate",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "LatestChapterNumber",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "LatestChapterTitle",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "TotalBookmarks",
                table: "Novels");
        }
    }
}
