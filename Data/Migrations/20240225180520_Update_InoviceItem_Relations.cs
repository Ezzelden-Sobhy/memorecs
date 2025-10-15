using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_InoviceItem_Relations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalPrice",
                table: "InvoiceItem",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItem_ProductPriceId",
                table: "InvoiceItem",
                column: "ProductPriceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItem_WearhouseItemId",
                table: "InvoiceItem",
                column: "WearhouseItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItem_ProductPrice_ProductPriceId",
                table: "InvoiceItem",
                column: "ProductPriceId",
                principalTable: "ProductPrice",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItem_WearhouseItem_WearhouseItemId",
                table: "InvoiceItem",
                column: "WearhouseItemId",
                principalTable: "WearhouseItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItem_ProductPrice_ProductPriceId",
                table: "InvoiceItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItem_WearhouseItem_WearhouseItemId",
                table: "InvoiceItem");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceItem_ProductPriceId",
                table: "InvoiceItem");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceItem_WearhouseItemId",
                table: "InvoiceItem");

            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "InvoiceItem");
        }
    }
}
