using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doan_LTQL.Data
{
    public class NhaCungCap
    {
        public int ID { get; set; } // Khóa chính
        public string TenNhaCungCap { get; set; } // Tên vườn hoa hoặc công ty cung cấp

        // Mối quan hệ: Một nhà cung cấp có thể có nhiều mặt hàng hoa
        public virtual ObservableCollectionListSource<Hoa> Hoa { get; set; } = new();
    }
}
