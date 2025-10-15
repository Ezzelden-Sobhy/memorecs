using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_Language : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialCategoryItemSubject_AspNetUsers_CreatedById",
                table: "MaterialCategoryItemSubject");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialCategoryItemSubject_AspNetUsers_UpdatedById",
                table: "MaterialCategoryItemSubject");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialCategoryItemSubject_Language_LanguageId",
                table: "MaterialCategoryItemSubject");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialCategoryItemSubject_MaterialCategoryItem_MaterialIt~",
                table: "MaterialCategoryItemSubject");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaterialCategoryItemSubject",
                table: "MaterialCategoryItemSubject");

            migrationBuilder.RenameTable(
                name: "MaterialCategoryItemSubject",
                newName: "MaterialItemSubject");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialCategoryItemSubject_UpdatedById",
                table: "MaterialItemSubject",
                newName: "IX_MaterialItemSubject_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialCategoryItemSubject_MaterialItemId",
                table: "MaterialItemSubject",
                newName: "IX_MaterialItemSubject_MaterialItemId");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialCategoryItemSubject_LanguageId",
                table: "MaterialItemSubject",
                newName: "IX_MaterialItemSubject_LanguageId");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialCategoryItemSubject_CreatedById",
                table: "MaterialItemSubject",
                newName: "IX_MaterialItemSubject_CreatedById");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Language",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                table: "Language",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaterialItemSubject",
                table: "MaterialItemSubject",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Language_CreatedById",
                table: "Language",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Language_UpdatedById",
                table: "Language",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Language_AspNetUsers_CreatedById",
                table: "Language",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Language_AspNetUsers_UpdatedById",
                table: "Language",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialItemSubject_AspNetUsers_CreatedById",
                table: "MaterialItemSubject",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialItemSubject_AspNetUsers_UpdatedById",
                table: "MaterialItemSubject",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialItemSubject_Language_LanguageId",
                table: "MaterialItemSubject",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialItemSubject_MaterialCategoryItem_MaterialItemId",
                table: "MaterialItemSubject",
                column: "MaterialItemId",
                principalTable: "MaterialCategoryItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Language_AspNetUsers_CreatedById",
                table: "Language");

            migrationBuilder.DropForeignKey(
                name: "FK_Language_AspNetUsers_UpdatedById",
                table: "Language");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialItemSubject_AspNetUsers_CreatedById",
                table: "MaterialItemSubject");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialItemSubject_AspNetUsers_UpdatedById",
                table: "MaterialItemSubject");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialItemSubject_Language_LanguageId",
                table: "MaterialItemSubject");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialItemSubject_MaterialCategoryItem_MaterialItemId",
                table: "MaterialItemSubject");

            migrationBuilder.DropIndex(
                name: "IX_Language_CreatedById",
                table: "Language");

            migrationBuilder.DropIndex(
                name: "IX_Language_UpdatedById",
                table: "Language");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaterialItemSubject",
                table: "MaterialItemSubject");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Language");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Language");

            migrationBuilder.RenameTable(
                name: "MaterialItemSubject",
                newName: "MaterialCategoryItemSubject");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialItemSubject_UpdatedById",
                table: "MaterialCategoryItemSubject",
                newName: "IX_MaterialCategoryItemSubject_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialItemSubject_MaterialItemId",
                table: "MaterialCategoryItemSubject",
                newName: "IX_MaterialCategoryItemSubject_MaterialItemId");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialItemSubject_LanguageId",
                table: "MaterialCategoryItemSubject",
                newName: "IX_MaterialCategoryItemSubject_LanguageId");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialItemSubject_CreatedById",
                table: "MaterialCategoryItemSubject",
                newName: "IX_MaterialCategoryItemSubject_CreatedById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaterialCategoryItemSubject",
                table: "MaterialCategoryItemSubject",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialCategoryItemSubject_AspNetUsers_CreatedById",
                table: "MaterialCategoryItemSubject",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialCategoryItemSubject_AspNetUsers_UpdatedById",
                table: "MaterialCategoryItemSubject",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialCategoryItemSubject_Language_LanguageId",
                table: "MaterialCategoryItemSubject",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialCategoryItemSubject_MaterialCategoryItem_MaterialIt~",
                table: "MaterialCategoryItemSubject",
                column: "MaterialItemId",
                principalTable: "MaterialCategoryItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
