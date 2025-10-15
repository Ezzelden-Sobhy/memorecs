using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUpdatedByInStakeHolderTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "StakeHolderTransactions",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StakeHolderTransactions_UpdatedById",
                table: "StakeHolderTransactions",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_StakeHolderTransactions_AspNetUsers_UpdatedById",
                table: "StakeHolderTransactions",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StakeHolderTransactions_AspNetUsers_UpdatedById",
                table: "StakeHolderTransactions");

            migrationBuilder.DropIndex(
                name: "IX_StakeHolderTransactions_UpdatedById",
                table: "StakeHolderTransactions");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "StakeHolderTransactions");
        }
    }
}
