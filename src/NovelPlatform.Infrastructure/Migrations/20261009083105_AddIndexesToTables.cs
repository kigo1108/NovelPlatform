using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesToTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ReadingHistories_Novels_NovelId1",
            //    table: "ReadingHistories");

            //migrationBuilder.DropIndex(
            //    name: "IX_ReadingHistories_NovelId1",
            //    table: "ReadingHistories");

            migrationBuilder.DropColumn(
                name: "NovelId1",
                table: "ReadingHistories");

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Novels",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Authors",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Novels_AverageRating",
                table: "Novels",
                column: "AverageRating");

            migrationBuilder.CreateIndex(
                name: "IX_Novels_CreatedDate",
                table: "Novels",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Novels_Slug",
                table: "Novels",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Novels_TotalBookmarks",
                table: "Novels",
                column: "TotalBookmarks");

            migrationBuilder.CreateIndex(
                name: "IX_Novels_TotalViews",
                table: "Novels",
                column: "TotalViews");

            migrationBuilder.CreateIndex(
                name: "IX_NovelReviews_CreatedDate",
                table: "NovelReviews",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_CreatedDate",
                table: "Comments",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_CreatedDate",
                table: "Chapters",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_NovelId_ChapterNumber",
                table: "Chapters",
                columns: new[] { "NovelId", "ChapterNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_PublishDate",
                table: "Chapters",
                column: "PublishDate");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_CreatedDate",
                table: "Authors",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_Slug",
                table: "Authors",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Novels_AverageRating",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_Novels_CreatedDate",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_Novels_Slug",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_Novels_TotalBookmarks",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_Novels_TotalViews",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_NovelReviews_CreatedDate",
                table: "NovelReviews");

            migrationBuilder.DropIndex(
                name: "IX_Comments_CreatedDate",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Chapters_CreatedDate",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_Chapters_NovelId_ChapterNumber",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_Chapters_PublishDate",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_Authors_CreatedDate",
                table: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Authors_Slug",
                table: "Authors");

            migrationBuilder.AddColumn<Guid>(
                name: "NovelId1",
                table: "ReadingHistories",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Novels",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Authors",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReadingHistories_NovelId1",
                table: "ReadingHistories",
                column: "NovelId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ReadingHistories_Novels_NovelId1",
                table: "ReadingHistories",
                column: "NovelId1",
                principalTable: "Novels",
                principalColumn: "Id");
        }
    }
}
