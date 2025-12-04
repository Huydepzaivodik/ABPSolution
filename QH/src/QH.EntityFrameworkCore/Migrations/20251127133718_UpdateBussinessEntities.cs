using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QH.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBussinessEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AppAttributes",
                table: "AppAttributes");

            migrationBuilder.RenameTable(
                name: "AppAttributes",
                newName: "AppProductAttributes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppProductAttributes",
                table: "AppProductAttributes",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AppProductAttributes",
                table: "AppProductAttributes");

            migrationBuilder.RenameTable(
                name: "AppProductAttributes",
                newName: "AppAttributes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppAttributes",
                table: "AppAttributes",
                column: "Id");
        }
    }
}
