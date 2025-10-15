using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_WearhouseQrCodeRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovedRequests",
                table: "WearhouseItem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanceledRequests",
                table: "WearhouseItem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PendingRequests",
                table: "WearhouseItem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Requests",
                table: "WearhouseItem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedRequests",
                table: "Wearhouse",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanceledRequests",
                table: "Wearhouse",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PendingRequests",
                table: "Wearhouse",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Requests",
                table: "Wearhouse",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "WearhouseProductGenerateQRCodeRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WearhouseItemId = table.Column<int>(type: "integer", nullable: false),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: true),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WearhouseProductGenerateQRCodeRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WearhouseProductGenerateQRCodeRequest_WearhouseItem_Wearhou~",
                        column: x => x.WearhouseItemId,
                        principalTable: "WearhouseItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseProductGenerateQRCodeRequest_Wearhouse_WearhouseId",
                        column: x => x.WearhouseId,
                        principalTable: "Wearhouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_WearhouseId",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "WearhouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_WearhouseItemId",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "WearhouseItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropColumn(
                name: "ApprovedRequests",
                table: "WearhouseItem");

            migrationBuilder.DropColumn(
                name: "CanceledRequests",
                table: "WearhouseItem");

            migrationBuilder.DropColumn(
                name: "PendingRequests",
                table: "WearhouseItem");

            migrationBuilder.DropColumn(
                name: "Requests",
                table: "WearhouseItem");

            migrationBuilder.DropColumn(
                name: "ApprovedRequests",
                table: "Wearhouse");

            migrationBuilder.DropColumn(
                name: "CanceledRequests",
                table: "Wearhouse");

            migrationBuilder.DropColumn(
                name: "PendingRequests",
                table: "Wearhouse");

            migrationBuilder.DropColumn(
                name: "Requests",
                table: "Wearhouse");
        }
    }
}
