using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationToReadingHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "NovelId1",
                table: "ReadingHistories",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReadingHistories_LastChapterId",
                table: "ReadingHistories",
                column: "LastChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingHistories_NovelId1",
                table: "ReadingHistories",
                column: "NovelId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ReadingHistories_Chapters_LastChapterId",
                table: "ReadingHistories",
                column: "LastChapterId",
                principalTable: "Chapters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReadingHistories_Novels_NovelId1",
                table: "ReadingHistories",
                column: "NovelId1",
                principalTable: "Novels",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReadingHistories_Chapters_LastChapterId",
                table: "ReadingHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_ReadingHistories_Novels_NovelId1",
                table: "ReadingHistories");

            migrationBuilder.DropIndex(
                name: "IX_ReadingHistories_LastChapterId",
                table: "ReadingHistories");

            migrationBuilder.DropIndex(
                name: "IX_ReadingHistories_NovelId1",
                table: "ReadingHistories");

            migrationBuilder.DropColumn(
                name: "NovelId1",
                table: "ReadingHistories");
        }
    }
}
