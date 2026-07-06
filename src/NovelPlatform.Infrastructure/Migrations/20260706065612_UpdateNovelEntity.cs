using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNovelEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CoverFileId",
                table: "Novels",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Novels",
                type: "varchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Novels_AuthorId",
                table: "Novels",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Novels_CoverFileId",
                table: "Novels",
                column: "CoverFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Novels_FileStorages_CoverFileId",
                table: "Novels",
                column: "CoverFileId",
                principalTable: "FileStorages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Novels_Users_AuthorId",
                table: "Novels",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Novels_FileStorages_CoverFileId",
                table: "Novels");

            migrationBuilder.DropForeignKey(
                name: "FK_Novels_Users_AuthorId",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_Novels_AuthorId",
                table: "Novels");

            migrationBuilder.DropIndex(
                name: "IX_Novels_CoverFileId",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "CoverFileId",
                table: "Novels");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Novels");
        }
    }
}
