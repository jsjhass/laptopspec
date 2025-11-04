using Microsoft.EntityFrameworkCore.Migrations;

namespace Laptopspec.Data.Migrations
{
    public partial class Laptopspecmigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LaptopDetail",
                columns: table => new
                {
                    LaptopId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LaptopName = table.Column<string>(type: "TEXT", nullable: true),
                    Brand = table.Column<string>(type: "TEXT", nullable: true),
                    Processor = table.Column<string>(type: "TEXT", nullable: true),
                    Ram = table.Column<string>(type: "TEXT", nullable: true),
                    DisplaySize = table.Column<string>(type: "TEXT", nullable: true),
                    Ssd = table.Column<string>(type: "TEXT", nullable: true),
                    UsbPort = table.Column<int>(type: "INTEGER", nullable: false),
                    HdmiPort = table.Column<int>(type: "INTEGER", nullable: false),
                    Os = table.Column<string>(type: "TEXT", nullable: true),
                    Camera = table.Column<string>(type: "TEXT", nullable: true),
                    Speaker = table.Column<string>(type: "TEXT", nullable: true),
                    GraphicsCard = table.Column<string>(type: "TEXT", nullable: true),
                    Price = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaptopDetail", x => x.LaptopId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LaptopDetail");
        }
    }
}
