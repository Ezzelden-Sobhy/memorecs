using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_product_templateId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TemplateId",
                table: "Product",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseTemplate",
                table: "Product",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Product_TemplateId",
                table: "Product",
                column: "TemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Template_TemplateId",
                table: "Product",
                column: "TemplateId",
                principalTable: "Template",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Template_TemplateId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_TemplateId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "UseTemplate",
                table: "Product");
        }
    }
}
