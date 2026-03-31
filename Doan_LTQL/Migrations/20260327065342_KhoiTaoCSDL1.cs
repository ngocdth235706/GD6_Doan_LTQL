using Microsoft.EntityFrameworkCore.Migrations;

namespace Doan_LTQL.Migrations
{
    public partial class KhoiTaoCSDL1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenNCC",
                table: "NhaCungCap",
                newName: "TenNhaCungCap");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenNhaCungCap",
                table: "NhaCungCap",
                newName: "TenNCC");
        }
    }
}
