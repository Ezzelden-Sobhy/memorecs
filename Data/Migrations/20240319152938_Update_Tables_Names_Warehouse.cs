using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Tables_Names_Warehouse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_Wearhouse_WearhouseId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItem_WearhouseItem_WearhouseItemId",
                table: "InvoiceItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Record_WearhouseProductGenerateQRCodeRequest_WearhouseProdu~",
                table: "Record");

            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryTransaction_Wearhouse_WearhouseId",
                table: "TreasuryTransaction");

            migrationBuilder.DropTable(
                name: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.DropTable(
                name: "WearhouseTreasuryTransaction");

            migrationBuilder.DropTable(
                name: "WearhouseItem");

            migrationBuilder.DropTable(
                name: "WearhouseTreasury");

            migrationBuilder.DropTable(
                name: "Wearhouse");

            migrationBuilder.RenameColumn(
                name: "WearhouseId",
                table: "TreasuryTransaction",
                newName: "WarehouseId");

            migrationBuilder.RenameIndex(
                name: "IX_TreasuryTransaction_WearhouseId",
                table: "TreasuryTransaction",
                newName: "IX_TreasuryTransaction_WarehouseId");

            migrationBuilder.RenameColumn(
                name: "WearhouseProductGenerateQRCodeRequestId",
                table: "Record",
                newName: "WarehouseProductGenerateQRCodeRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Record_WearhouseProductGenerateQRCodeRequestId",
                table: "Record",
                newName: "IX_Record_WarehouseProductGenerateQRCodeRequestId");

            migrationBuilder.RenameColumn(
                name: "WearhouseItemId",
                table: "InvoiceItem",
                newName: "WarehouseItemId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceItem_WearhouseItemId",
                table: "InvoiceItem",
                newName: "IX_InvoiceItem_WarehouseItemId");

            migrationBuilder.RenameColumn(
                name: "WearhouseId",
                table: "Invoice",
                newName: "WarehouseId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoice_WearhouseId",
                table: "Invoice",
                newName: "IX_Invoice_WarehouseId");

            migrationBuilder.CreateTable(
                name: "Warehouse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CityId = table.Column<int>(type: "integer", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    Location = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Available = table.Column<int>(type: "integer", nullable: false),
                    Damaged = table.Column<int>(type: "integer", nullable: false),
                    Reserved = table.Column<int>(type: "integer", nullable: false),
                    Sold = table.Column<int>(type: "integer", nullable: false),
                    Orders = table.Column<int>(type: "integer", nullable: false),
                    Requests = table.Column<int>(type: "integer", nullable: false),
                    ApprovedRequests = table.Column<int>(type: "integer", nullable: false),
                    PendingRequests = table.Column<int>(type: "integer", nullable: false),
                    CanceledRequests = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Warehouse_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Warehouse_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Warehouse_City_CityId",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Warehouse_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    WarehouseId = table.Column<int>(type: "integer", nullable: false),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Available = table.Column<int>(type: "integer", nullable: false),
                    Damaged = table.Column<int>(type: "integer", nullable: false),
                    Reserved = table.Column<int>(type: "integer", nullable: false),
                    Sold = table.Column<int>(type: "integer", nullable: false),
                    Orders = table.Column<int>(type: "integer", nullable: false),
                    Requests = table.Column<int>(type: "integer", nullable: false),
                    ApprovedRequests = table.Column<int>(type: "integer", nullable: false),
                    PendingRequests = table.Column<int>(type: "integer", nullable: false),
                    CanceledRequests = table.Column<int>(type: "integer", nullable: false),
                    NotAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: true),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseItem_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseItem_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseItem_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseTreasury",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WarehouseId = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_WarehouseTreasury", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasury_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasury_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasury_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseProductGenerateQRCodeRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WarehouseItemId = table.Column<int>(type: "integer", nullable: false),
                    WarehouseId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: true),
                    TimeLimit = table.Column<int>(type: "integer", nullable: true),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseProductGenerateQRCodeRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseProductGenerateQRCodeRequest_AspNetUsers_CreatedBy~",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseProductGenerateQRCodeRequest_AspNetUsers_UpdatedBy~",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseProductGenerateQRCodeRequest_WarehouseItem_Warehou~",
                        column: x => x.WarehouseItemId,
                        principalTable: "WarehouseItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseProductGenerateQRCodeRequest_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseTreasuryTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WarehouseTreasuryId = table.Column<int>(type: "integer", nullable: false),
                    WarehouseId = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_WarehouseTreasuryTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasuryTransaction_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasuryTransaction_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasuryTransaction_Invoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasuryTransaction_WarehouseTreasury_WarehouseTre~",
                        column: x => x.WarehouseTreasuryId,
                        principalTable: "WarehouseTreasury",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTreasuryTransaction_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CityId",
                table: "Warehouse",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CountryId",
                table: "Warehouse",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CreatedById",
                table: "Warehouse",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_UpdatedById",
                table: "Warehouse",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseItem_CreatedById",
                table: "WarehouseItem",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseItem_ProductId",
                table: "WarehouseItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseItem_UpdatedById",
                table: "WarehouseItem",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseItem_WarehouseId",
                table: "WarehouseItem",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseProductGenerateQRCodeRequest_CreatedById",
                table: "WarehouseProductGenerateQRCodeRequest",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseProductGenerateQRCodeRequest_UpdatedById",
                table: "WarehouseProductGenerateQRCodeRequest",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseProductGenerateQRCodeRequest_WarehouseId",
                table: "WarehouseProductGenerateQRCodeRequest",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseProductGenerateQRCodeRequest_WarehouseItemId",
                table: "WarehouseProductGenerateQRCodeRequest",
                column: "WarehouseItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasury_CreatedById",
                table: "WarehouseTreasury",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasury_UpdatedById",
                table: "WarehouseTreasury",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasury_WarehouseId",
                table: "WarehouseTreasury",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasuryTransaction_CreatedById",
                table: "WarehouseTreasuryTransaction",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasuryTransaction_InvoiceId",
                table: "WarehouseTreasuryTransaction",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasuryTransaction_UpdatedById",
                table: "WarehouseTreasuryTransaction",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasuryTransaction_WarehouseId",
                table: "WarehouseTreasuryTransaction",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTreasuryTransaction_WarehouseTreasuryId",
                table: "WarehouseTreasuryTransaction",
                column: "WarehouseTreasuryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_Warehouse_WarehouseId",
                table: "Invoice",
                column: "WarehouseId",
                principalTable: "Warehouse",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItem_WarehouseItem_WarehouseItemId",
                table: "InvoiceItem",
                column: "WarehouseItemId",
                principalTable: "WarehouseItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Record_WarehouseProductGenerateQRCodeRequest_WarehouseProdu~",
                table: "Record",
                column: "WarehouseProductGenerateQRCodeRequestId",
                principalTable: "WarehouseProductGenerateQRCodeRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryTransaction_Warehouse_WarehouseId",
                table: "TreasuryTransaction",
                column: "WarehouseId",
                principalTable: "Warehouse",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_Warehouse_WarehouseId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItem_WarehouseItem_WarehouseItemId",
                table: "InvoiceItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Record_WarehouseProductGenerateQRCodeRequest_WarehouseProdu~",
                table: "Record");

            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryTransaction_Warehouse_WarehouseId",
                table: "TreasuryTransaction");

            migrationBuilder.DropTable(
                name: "WarehouseProductGenerateQRCodeRequest");

            migrationBuilder.DropTable(
                name: "WarehouseTreasuryTransaction");

            migrationBuilder.DropTable(
                name: "WarehouseItem");

            migrationBuilder.DropTable(
                name: "WarehouseTreasury");

            migrationBuilder.DropTable(
                name: "Warehouse");

            migrationBuilder.RenameColumn(
                name: "WarehouseId",
                table: "TreasuryTransaction",
                newName: "WearhouseId");

            migrationBuilder.RenameIndex(
                name: "IX_TreasuryTransaction_WarehouseId",
                table: "TreasuryTransaction",
                newName: "IX_TreasuryTransaction_WearhouseId");

            migrationBuilder.RenameColumn(
                name: "WarehouseProductGenerateQRCodeRequestId",
                table: "Record",
                newName: "WearhouseProductGenerateQRCodeRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Record_WarehouseProductGenerateQRCodeRequestId",
                table: "Record",
                newName: "IX_Record_WearhouseProductGenerateQRCodeRequestId");

            migrationBuilder.RenameColumn(
                name: "WarehouseItemId",
                table: "InvoiceItem",
                newName: "WearhouseItemId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceItem_WarehouseItemId",
                table: "InvoiceItem",
                newName: "IX_InvoiceItem_WearhouseItemId");

            migrationBuilder.RenameColumn(
                name: "WarehouseId",
                table: "Invoice",
                newName: "WearhouseId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoice_WarehouseId",
                table: "Invoice",
                newName: "IX_Invoice_WearhouseId");

            migrationBuilder.CreateTable(
                name: "Wearhouse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CityId = table.Column<int>(type: "integer", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    ApprovedRequests = table.Column<int>(type: "integer", nullable: false),
                    Available = table.Column<int>(type: "integer", nullable: false),
                    CanceledRequests = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Damaged = table.Column<int>(type: "integer", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Orders = table.Column<int>(type: "integer", nullable: false),
                    PendingRequests = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Requests = table.Column<int>(type: "integer", nullable: false),
                    Reserved = table.Column<int>(type: "integer", nullable: false),
                    Sold = table.Column<int>(type: "integer", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wearhouse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wearhouse_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Wearhouse_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Wearhouse_City_CityId",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Wearhouse_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WearhouseItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    ApprovedRequests = table.Column<int>(type: "integer", nullable: false),
                    Available = table.Column<int>(type: "integer", nullable: false),
                    CanceledRequests = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Damaged = table.Column<int>(type: "integer", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: true),
                    NotAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    Orders = table.Column<int>(type: "integer", nullable: false),
                    PendingRequests = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Requests = table.Column<int>(type: "integer", nullable: false),
                    Reserved = table.Column<int>(type: "integer", nullable: false),
                    Sold = table.Column<int>(type: "integer", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WearhouseItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WearhouseItem_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseItem_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseItem_Wearhouse_WearhouseId",
                        column: x => x.WearhouseId,
                        principalTable: "Wearhouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WearhouseTreasury",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    LastBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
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
                name: "WearhouseProductGenerateQRCodeRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    WearhouseItemId = table.Column<int>(type: "integer", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false),
                    TimeLimit = table.Column<int>(type: "integer", nullable: true),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WearhouseProductGenerateQRCodeRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WearhouseProductGenerateQRCodeRequest_AspNetUsers_CreatedBy~",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WearhouseProductGenerateQRCodeRequest_AspNetUsers_UpdatedBy~",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.CreateTable(
                name: "WearhouseTreasuryTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedById = table.Column<string>(type: "text", nullable: true),
                    InvoiceId = table.Column<int>(type: "integer", nullable: false),
                    UpdatedById = table.Column<string>(type: "text", nullable: true),
                    WearhouseId = table.Column<int>(type: "integer", nullable: false),
                    WearhouseTreasuryId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
                    Hidden = table.Column<bool>(type: "boolean", nullable: false),
                    LastBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    TreasuryTransactionFrom = table.Column<int>(type: "integer", nullable: false),
                    TreasuryTransactionType = table.Column<int>(type: "integer", nullable: false),
                    UpdatedOnUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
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
                name: "IX_Wearhouse_CityId",
                table: "Wearhouse",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Wearhouse_CountryId",
                table: "Wearhouse",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Wearhouse_CreatedById",
                table: "Wearhouse",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Wearhouse_UpdatedById",
                table: "Wearhouse",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseItem_CreatedById",
                table: "WearhouseItem",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseItem_ProductId",
                table: "WearhouseItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseItem_UpdatedById",
                table: "WearhouseItem",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseItem_WearhouseId",
                table: "WearhouseItem",
                column: "WearhouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_CreatedById",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_UpdatedById",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_WearhouseId",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "WearhouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WearhouseProductGenerateQRCodeRequest_WearhouseItemId",
                table: "WearhouseProductGenerateQRCodeRequest",
                column: "WearhouseItemId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_Wearhouse_WearhouseId",
                table: "Invoice",
                column: "WearhouseId",
                principalTable: "Wearhouse",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItem_WearhouseItem_WearhouseItemId",
                table: "InvoiceItem",
                column: "WearhouseItemId",
                principalTable: "WearhouseItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Record_WearhouseProductGenerateQRCodeRequest_WearhouseProdu~",
                table: "Record",
                column: "WearhouseProductGenerateQRCodeRequestId",
                principalTable: "WearhouseProductGenerateQRCodeRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryTransaction_Wearhouse_WearhouseId",
                table: "TreasuryTransaction",
                column: "WearhouseId",
                principalTable: "Wearhouse",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
