using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_QrcodeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Record_Group_GroupId",
                table: "Record");

            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "Record",
                newName: "WearhouseProductGenerateQRCodeRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Record_GroupId",
                table: "Record",
                newName: "IX_Record_WearhouseProductGenerateQRCodeRequestId");

            migrationBuilder.AddColumn<int>(
                name: "TimeLimit",
                table: "WearhouseProductGenerateQRCodeRequest",
                type: "integer",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Record_WearhouseProductGenerateQRCodeRequest_WearhouseProdu~",
                table: "Record",
                column: "WearhouseProductGenerateQRCodeRequestId",
                principalTable: "WearhouseProductGenerateQRCodeRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Record_WearhouseProductGenerateQRCodeRequest_WearhouseProdu~",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "TimeLimit",
                table: "WearhouseProductGenerateQRCodeRequest");

            migrationBuilder.RenameColumn(
                name: "WearhouseProductGenerateQRCodeRequestId",
                table: "Record",
                newName: "GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Record_WearhouseProductGenerateQRCodeRequestId",
                table: "Record",
                newName: "IX_Record_GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Record_Group_GroupId",
                table: "Record",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
