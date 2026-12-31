using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthTokenType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tokens are stored as SHA-256 hashes from now on, so the old plain-text rows
            // can never match again. Everyone signs in once more.
            migrationBuilder.Sql("DELETE FROM auth_token;");

            migrationBuilder.DropForeignKey(
                name: "FK_review_product_ProductId",
                table: "review");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "auth_token",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Refresh");

            migrationBuilder.CreateIndex(
                name: "IX_review_CreatedAt",
                table: "review",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_auth_token_RefreshToken",
                table: "auth_token",
                column: "RefreshToken");

            migrationBuilder.AddForeignKey(
                name: "FK_review_product_ProductId",
                table: "review",
                column: "ProductId",
                principalTable: "product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_review_product_ProductId",
                table: "review");

            migrationBuilder.DropIndex(
                name: "IX_review_CreatedAt",
                table: "review");

            migrationBuilder.DropIndex(
                name: "IX_auth_token_RefreshToken",
                table: "auth_token");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "auth_token");

            migrationBuilder.AddForeignKey(
                name: "FK_review_product_ProductId",
                table: "review",
                column: "ProductId",
                principalTable: "product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
