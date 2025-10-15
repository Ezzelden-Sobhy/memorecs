using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_WearhouseQrCodeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "WearhouseProductGenerateQRCodeRequest",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "WearhouseProductGenerateQRCodeRequest",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_CreatedById",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_UpdatedById",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_WearhouseProductGenerateQRCodeRequest_AspNetUsers_CreatedBy~",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WearhouseProductGenerateQRCodeRequest_AspNetUsers_UpdatedBy~",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WearhouseProductGenerateQRCodeRequest_AspNetUsers_CreatedBy~",
                table: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_WearhouseProductGenerateQRCodeRequest_AspNetUsers_UpdatedBy~",
                table: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_CreatedById",
                table: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_UpdatedById",
                table: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "WearhouseProductGenerateQRCodeRequest");
        }
    }
}
