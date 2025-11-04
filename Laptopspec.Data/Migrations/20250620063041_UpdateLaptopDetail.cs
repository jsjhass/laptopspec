using Microsoft.EntityFrameworkCore.Migrations;

namespace Laptopspec.Data.Migrations
{
    public partial class UpdateLaptopDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Battery",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BatteryBackup",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BatteryType",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bluetooth",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cache",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayType",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ethernet",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Headphone",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessorCores",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessorSpeed",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefreshRate",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Weight",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Wifi",
                table: "LaptopDetail",
                type: "TEXT",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Battery",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "BatteryBackup",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "BatteryType",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Bluetooth",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Cache",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "DisplayType",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Ethernet",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Headphone",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "ProcessorCores",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "ProcessorSpeed",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "RefreshRate",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Resolution",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "LaptopDetail");

            migrationBuilder.DropColumn(
                name: "Wifi",
                table: "LaptopDetail");
        }
    }
}
