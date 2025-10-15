using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_DistributorClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "DistributorClient",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "DistributorClient",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DistributorClient_CreatedById",
                table: "DistributorClient",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DistributorClient_UpdatedById",
                table: "DistributorClient",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DistributorClient_AspNetUsers_CreatedById",
                table: "DistributorClient",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DistributorClient_AspNetUsers_UpdatedById",
                table: "DistributorClient",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DistributorClient_AspNetUsers_CreatedById",
                table: "DistributorClient");

            migrationBuilder.DropForeignKey(
                name: "FK_DistributorClient_AspNetUsers_UpdatedById",
                table: "DistributorClient");

            migrationBuilder.DropIndex(
                name: "IX_DistributorClient_CreatedById",
                table: "DistributorClient");

            migrationBuilder.DropIndex(
                name: "IX_DistributorClient_UpdatedById",
                table: "DistributorClient");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "DistributorClient");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "DistributorClient");
        }
    }
}
