using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class addmewpropertiesinblock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArDescription",
                table: "Blocks",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnDescription",
                table: "Blocks",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArDescription",
                table: "Blocks");

            migrationBuilder.DropColumn(
                name: "EnDescription",
                table: "Blocks");
        }
    }
}
