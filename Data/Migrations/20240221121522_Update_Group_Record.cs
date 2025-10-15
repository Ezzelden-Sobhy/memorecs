using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Group_Record : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Partner_LeadId",
                table: "Partner");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Group");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Record",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Record",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RecordDuration",
                table: "Record",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "Record",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Record_CreatedById",
                table: "Record",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Record_GroupId",
                table: "Record",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Record_UpdatedById",
                table: "Record",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Partner_LeadId",
                table: "Partner",
                column: "LeadId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Record_AspNetUsers_CreatedById",
                table: "Record",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Record_AspNetUsers_UpdatedById",
                table: "Record",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Record_Group_GroupId",
                table: "Record",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Record_AspNetUsers_CreatedById",
                table: "Record");

            migrationBuilder.DropForeignKey(
                name: "FK_Record_AspNetUsers_UpdatedById",
                table: "Record");

            migrationBuilder.DropForeignKey(
                name: "FK_Record_Group_GroupId",
                table: "Record");

            migrationBuilder.DropIndex(
                name: "IX_Record_CreatedById",
                table: "Record");

            migrationBuilder.DropIndex(
                name: "IX_Record_GroupId",
                table: "Record");

            migrationBuilder.DropIndex(
                name: "IX_Record_UpdatedById",
                table: "Record");

            migrationBuilder.DropIndex(
                name: "IX_Partner_LeadId",
                table: "Partner");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "RecordDuration",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Record");

            migrationBuilder.AddColumn<string>(
                name: "Quantity",
                table: "Group",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Partner_LeadId",
                table: "Partner",
                column: "LeadId");
        }
    }
}
