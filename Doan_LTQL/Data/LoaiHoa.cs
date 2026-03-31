using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doan_LTQL.Data
{
    public class LoaiHoa
    {
        public int ID { get; set; } 
        public string TenLoaiHoa { get; set; } 

        // Mối quan hệ: Một loại hoa có nhiều mẫu hoa cụ thể
        public virtual ObservableCollectionListSource<Hoa> Hoa { get; set; } = new();
    }
}
