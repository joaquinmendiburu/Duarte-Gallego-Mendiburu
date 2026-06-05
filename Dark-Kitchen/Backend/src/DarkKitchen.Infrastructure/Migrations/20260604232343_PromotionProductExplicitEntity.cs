using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DarkKitchen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PromotionProductExplicitEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionProducts_Products_ProductsId",
                table: "PromotionProducts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PromotionProducts",
                table: "PromotionProducts");

            migrationBuilder.RenameColumn(
                name: "ProductsId",
                table: "PromotionProducts",
                newName: "ProductId");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "PromotionProducts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_PromotionProducts",
                table: "PromotionProducts",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionProducts_ProductId",
                table: "PromotionProducts",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionProducts_Products_ProductId",
                table: "PromotionProducts",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionProducts_Products_ProductId",
                table: "PromotionProducts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PromotionProducts",
                table: "PromotionProducts");

            migrationBuilder.DropIndex(
                name: "IX_PromotionProducts_ProductId",
                table: "PromotionProducts");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "PromotionProducts");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "PromotionProducts",
                newName: "ProductsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PromotionProducts",
                table: "PromotionProducts",
                columns: new[] { "ProductsId", "PromotionId" });

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionProducts_Products_ProductsId",
                table: "PromotionProducts",
                column: "ProductsId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
