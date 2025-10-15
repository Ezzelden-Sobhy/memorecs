using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_UserWithQrCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Policy",
                table: "DistributorClient",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecordLimit",
                table: "DistributorClient",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int[]>(
                name: "RecordTypes",
                table: "DistributorClient",
                type: "integer[]",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserQrCode",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    DistributorClientId = table.Column<int>(type: "integer", nullable: true),
                    RecordId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: true),
                    RecordSource = table.Column<int>(type: "integer", nullable: true),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserQrCode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserQrCode_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserQrCode_DistributorClient_DistributorClientId",
                        column: x => x.DistributorClientId,
                        principalTable: "DistributorClient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserQrCode_Record_RecordId",
                        column: x => x.RecordId,
                        principalTable: "Record",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserQrCode_DistributorClientId",
                table: "UserQrCode",
                column: "DistributorClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserQrCode_RecordId",
                table: "UserQrCode",
                column: "RecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserQrCode_UserId",
                table: "UserQrCode",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserQrCode");

            migrationBuilder.DropColumn(
                name: "Policy",
                table: "DistributorClient");

            migrationBuilder.DropColumn(
                name: "RecordLimit",
                table: "DistributorClient");

            migrationBuilder.DropColumn(
                name: "RecordTypes",
                table: "DistributorClient");
        }
    }
}
