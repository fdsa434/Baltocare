using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Baltocare.dl.Migrations
{
    /// <inheritdoc />
    public partial class edittype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Typeid",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Type",
                columns: table => new
                {
                    TypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Type", x => x.TypeID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Typeid",
                table: "Products",
                column: "Typeid");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Type_Typeid",
                table: "Products",
                column: "Typeid",
                principalTable: "Type",
                principalColumn: "TypeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Type_Typeid",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Type");

            migrationBuilder.DropIndex(
                name: "IX_Products_Typeid",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Typeid",
                table: "Products");
        }
    }
}
