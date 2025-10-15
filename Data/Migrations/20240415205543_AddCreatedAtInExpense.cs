using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedAtInExpense : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Expense",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "Expense",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expense_CreatedById",
                table: "Expense",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Expense_UpdatedById",
                table: "Expense",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Expense_AspNetUsers_CreatedById",
                table: "Expense",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expense_AspNetUsers_UpdatedById",
                table: "Expense",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expense_AspNetUsers_CreatedById",
                table: "Expense");

            migrationBuilder.DropForeignKey(
                name: "FK_Expense_AspNetUsers_UpdatedById",
                table: "Expense");

            migrationBuilder.DropIndex(
                name: "IX_Expense_CreatedById",
                table: "Expense");

            migrationBuilder.DropIndex(
                name: "IX_Expense_UpdatedById",
                table: "Expense");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Expense");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Expense");
        }
    }
}
