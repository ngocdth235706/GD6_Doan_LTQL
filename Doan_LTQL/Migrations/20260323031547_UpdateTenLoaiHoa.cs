using Microsoft.EntityFrameworkCore.Migrations;

namespace Doan_LTQL.Migrations
{
    public partial class UpdateTenLoaiHoa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenLoai",
                table: "LoaiHoa",
                newName: "TenLoaiHoa");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenLoaiHoa",
                table: "LoaiHoa",
                newName: "TenLoai");
        }
    }
}
