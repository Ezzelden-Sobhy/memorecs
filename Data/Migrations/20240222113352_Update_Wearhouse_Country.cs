using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Wearhouse_Country : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "Wearhouse",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Wearhouse_CountryId",
                table: "Wearhouse",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wearhouse_Country_CountryId",
                table: "Wearhouse",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wearhouse_Country_CountryId",
                table: "Wearhouse");

            migrationBuilder.DropIndex(
                name: "IX_Wearhouse_CountryId",
                table: "Wearhouse");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "Wearhouse");
        }
    }
}
