using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Lead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "Lead",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lead_UpdatedById",
                table: "Lead",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Lead_AspNetUsers_UpdatedById",
                table: "Lead",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lead_AspNetUsers_UpdatedById",
                table: "Lead");

            migrationBuilder.DropIndex(
                name: "IX_Lead_UpdatedById",
                table: "Lead");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Lead");
        }
    }
}
