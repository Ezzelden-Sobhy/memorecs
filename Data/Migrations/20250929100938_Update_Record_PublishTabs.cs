using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_Record_PublishTabs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PublishImage",
                table: "Record",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PublishLink",
                table: "Record",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PublishVideo",
                table: "Record",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PublishVoice",
                table: "Record",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublishImage",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "PublishLink",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "PublishVideo",
                table: "Record");

            migrationBuilder.DropColumn(
                name: "PublishVoice",
                table: "Record");
        }
    }
}
