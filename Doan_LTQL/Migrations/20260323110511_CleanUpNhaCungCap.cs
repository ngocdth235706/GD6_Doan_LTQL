using Microsoft.EntityFrameworkCore.Migrations;

namespace Doan_LTQL.Migrations
{
    public partial class CleanUpNhaCungCap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "NhaCungCap");

            migrationBuilder.DropColumn(
                name: "SoDienThoai",
                table: "NhaCungCap");

            migrationBuilder.RenameColumn(
                name: "TenNhaCungCap",
                table: "NhaCungCap",
                newName: "TenNCC");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenNCC",
                table: "NhaCungCap",
                newName: "TenNhaCungCap");

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "NhaCungCap",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoDienThoai",
                table: "NhaCungCap",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
