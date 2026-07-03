using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserProfileAvatarToFileStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "UserProfiles");

            migrationBuilder.AddColumn<Guid>(
                name: "AvatarFileId",
                table: "UserProfiles",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AvatarFileId",
                table: "UserProfiles",
                column: "AvatarFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfiles_FileStorages_AvatarFileId",
                table: "UserProfiles",
                column: "AvatarFileId",
                principalTable: "FileStorages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProfiles_FileStorages_AvatarFileId",
                table: "UserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_UserProfiles_AvatarFileId",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "AvatarFileId",
                table: "UserProfiles");

            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "UserProfiles",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
