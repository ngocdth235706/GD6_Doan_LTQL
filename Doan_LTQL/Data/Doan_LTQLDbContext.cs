using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doan_LTQL.Data
{
    public class Doan_LTQLDbContext : DbContext
    {
        public Doan_LTQLDbContext(DbContextOptions<Doan_LTQLDbContext> options)
            : base(options)
        {
        }

        public Doan_LTQLDbContext()
        {
        }

        public DbSet<LoaiHoa> LoaiHoa { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }
        public DbSet<Hoa> Hoa { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    System.Configuration.ConfigurationManager
                        .ConnectionStrings["Doan_LTQLConnection"]
                        .ConnectionString
                );
            }
        }
    }
}
