using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_record_OwnerById : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerById",
                table: "Record",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Record_OwnerById",
                table: "Record",
                column: "OwnerById");

            migrationBuilder.AddForeignKey(
                name: "FK_Record_AspNetUsers_OwnerById",
                table: "Record",
                column: "OwnerById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Record_AspNetUsers_OwnerById",
                table: "Record");

            migrationBuilder.DropIndex(
                name: "IX_Record_OwnerById",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "OwnerById",
                table: "Record");
        }
    }
}
