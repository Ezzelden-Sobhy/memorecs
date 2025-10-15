using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_ProductSettings_Users : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "ProductSetting",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "ProductSetting",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSetting_CreatedById",
                table: "ProductSetting",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSetting_UpdatedById",
                table: "ProductSetting",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductSetting_AspNetUsers_CreatedById",
                table: "ProductSetting",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductSetting_AspNetUsers_UpdatedById",
                table: "ProductSetting",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductSetting_AspNetUsers_CreatedById",
                table: "ProductSetting");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductSetting_AspNetUsers_UpdatedById",
                table: "ProductSetting");

            migrationBuilder.DropIndex(
                name: "IX_ProductSetting_CreatedById",
                table: "ProductSetting");

            migrationBuilder.DropIndex(
                name: "IX_ProductSetting_UpdatedById",
                table: "ProductSetting");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "ProductSetting");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "ProductSetting");
        }
    }
}
