using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doan_LTQL.Data
{
    public class Hoa
    {
        public int ID { get; set; }
        public int NhaCungCapID { get; set; }
        public int LoaiHoaID { get; set; }
        public string TenHoa { get; set; }
        public int DonGia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }

        public virtual LoaiHoa LoaiHoa { get; set; } = null!;
        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; } = new();
    }
    [NotMapped]
    public class DanhSachHoa
    {
        public int ID { get; set; }
        public int NhaCungCapID { get; set; }
        public string TenNhaCungCap { get; set; } 
        public int LoaiHoaID { get; set; }
        public string TenLoai { get; set; } 
        public string TenHoa { get; set; }
        public int DonGia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }
    }
}
