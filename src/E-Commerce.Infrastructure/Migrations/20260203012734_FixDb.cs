using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RedirectUrl",
                table: "notification");

            migrationBuilder.RenameColumn(
                name: "Message",
                table: "notification",
                newName: "Content");

            migrationBuilder.AddColumn<Guid>(
                name: "ReferenceId",
                table: "notification",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "notification",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_notification_UserId_IsRead",
                table: "notification",
                columns: new[] { "UserId", "IsRead" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_notification_UserId_IsRead",
                table: "notification");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                table: "notification");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "notification");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "notification",
                newName: "Message");

            migrationBuilder.AddColumn<string>(
                name: "RedirectUrl",
                table: "notification",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
