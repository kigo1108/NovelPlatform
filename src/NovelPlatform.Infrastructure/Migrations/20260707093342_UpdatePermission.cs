using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovelPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tạm thời tắt kiểm tra ràng buộc khóa ngoại
            migrationBuilder.Sql("SET foreign_key_checks = 0;");

            // Gỡ bỏ khóa ngoại theo đúng cú pháp MySQL/TiDB
            migrationBuilder.Sql("ALTER TABLE `RolePermissions` DROP FOREIGN KEY `FK_RolePermissions_Permissions_PermissionId`;");

            // Xóa cột PermissionId
            migrationBuilder.Sql("ALTER TABLE `RolePermissions` DROP COLUMN `PermissionId`;");

            // Bật lại kiểm tra ràng buộc khóa ngoại
            migrationBuilder.Sql("SET foreign_key_checks = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PermissionId",
                table: "RolePermissions",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_Permissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId",
                principalTable: "Permissions",
                principalColumn: "Id");
        }
    }
}
