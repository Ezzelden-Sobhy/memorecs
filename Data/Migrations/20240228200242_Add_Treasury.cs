using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_Treasury : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Available",
                table: "InvoiceItem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Closed",
                table: "Invoice",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Treasury",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    LastBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Treasury", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Treasury_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Treasury_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WearhouseTreasury",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    LastBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WearhouseTreasury", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasury_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasury_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasury_Wearhouse_WearhouseId",
                        column: x => x.WearhouseId,
                        principalTable: "Wearhouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreasuryTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    TreasuryId = table.Column<int>(type: "integer", nullable: false),
                    WearhouseId = table.Column<int>(type: "integer", nullable: true),
                    InvoiceId = table.Column<int>(type: "integer", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    LastBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    TreasuryTransactionType = table.Column<int>(type: "integer", nullable: false),
                    TreasuryTransactionFrom = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreasuryTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TreasuryTransaction_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreasuryTransaction_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreasuryTransaction_Invoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreasuryTransaction_Treasury_TreasuryId",
                        column: x => x.TreasuryId,
                        principalTable: "Treasury",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreasuryTransaction_Wearhouse_WearhouseId",
                        column: x => x.WearhouseId,
                        principalTable: "Wearhouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WearhouseTreasuryTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WearhouseTreasuryId = table.Column<int>(type: "integer", nullable: false),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    InvoiceId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    LastBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    TreasuryTransactionType = table.Column<int>(type: "integer", nullable: false),
                    TreasuryTransactionFrom = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WearhouseTreasuryTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasuryTransaction_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasuryTransaction_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasuryTransaction_Invoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasuryTransaction_WearhouseTreasury_WearhouseTre~",
                        column: x => x.WearhouseTreasuryId,
                        principalTable: "WearhouseTreasury",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseTreasuryTransaction_Wearhouse_WearhouseId",
                        column: x => x.WearhouseId,
                        principalTable: "Wearhouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Treasury_CreatedById",
                table: "Treasury",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Treasury_UpdatedById",
                table: "Treasury",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransaction_CreatedById",
                table: "TreasuryTransaction",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransaction_InvoiceId",
                table: "TreasuryTransaction",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransaction_TreasuryId",
                table: "TreasuryTransaction",
                column: "TreasuryId");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransaction_UpdatedById",
                table: "TreasuryTransaction",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransaction_WearhouseId",
                table: "TreasuryTransaction",
                column: "WearhouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasury_CreatedById",
                table: "WearhouseTreasury",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasury_UpdatedById",
                table: "WearhouseTreasury",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasury_WearhouseId",
                table: "WearhouseTreasury",
                column: "WearhouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasuryTransaction_CreatedById",
                table: "WearhouseTreasuryTransaction",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasuryTransaction_InvoiceId",
                table: "WearhouseTreasuryTransaction",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasuryTransaction_UpdatedById",
                table: "WearhouseTreasuryTransaction",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasuryTransaction_WearhouseId",
                table: "WearhouseTreasuryTransaction",
                column: "WearhouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseTreasuryTransaction_WearhouseTreasuryId",
                table: "WearhouseTreasuryTransaction",
                column: "WearhouseTreasuryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TreasuryTransaction");

            migrationBuilder.DropTable(
                name: "WearhouseTreasuryTransaction");

            migrationBuilder.DropTable(
                name: "Treasury");

            migrationBuilder.DropTable(
                name: "WearhouseTreasury");

            migrationBuilder.DropColumn(
                name: "Available",
                table: "InvoiceItem");

            migrationBuilder.DropColumn(
                name: "Closed",
                table: "Invoice");
        }
    }
}
