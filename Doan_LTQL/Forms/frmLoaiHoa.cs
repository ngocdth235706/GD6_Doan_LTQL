using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;
using ClosedXML.Excel;
using Doan_LTQL.Data;

namespace Doan_LTQL.Forms
{
    public partial class frmLoaiHoa : Form
    {
        // ===== KHAI BÁO BIẾN TOÀN CỤC  =====
        Doan_LTQLDbContext context = new Doan_LTQLDbContext();  // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false;  // Kiểm tra có nhấn vào nút Thêm hay không?
        int id;  // Lấy mã loại sản phẩm (dùng cho Sửa và Xóa)

        // ===== HÀM BẬT / TẮT CHỨC NĂNG =====
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLoaiHoa.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        public frmLoaiHoa()
        {
            InitializeComponent();
        }

        // ===== LOAD FORM =====
        private void frmLoaiHoa_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<LoaiHoa> lh = new List<LoaiHoa>();
            lh = context.LoaiHoa.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = lh;
            txtTenLoaiHoa.DataBindings.Clear();
            txtTenLoaiHoa.DataBindings.Add("Text", bindingSource, "TenLoaiHoa", false, DataSourceUpdateMode.Never);
            dataGridView1.DataSource = bindingSource;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        // ===== NÚT THÊM =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Đánh dấu đang ở chế độ Thêm
            xuLyThem = true;

            // Xóa trắng vùng nhập liệu
            txtTenLoaiHoa.Clear();

            // Cho phép nhập liệu
            txtTenLoaiHoa.Enabled = true;
            txtTenLoaiHoa.Focus();

            // Bật / tắt các nút theo trạng thái nhập liệu
            btnLuu.Enabled = true;
            btnHuyBo.Enabled = true;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        // ===== NÚT SỬA =====
        private void btnSua_Click(object sender, EventArgs e)
        {
            // Đánh dấu đang ở chế độ Sửa
            xuLyThem = false;

            // Kiểm tra có dòng nào được chọn không
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn loại hoa cần thay đổi!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Lấy ID dòng đang chọn
            id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            // Cho phép sửa dữ liệu
            txtTenLoaiHoa.Enabled = true;
            txtTenLoaiHoa.Focus();

            // Bật / tắt các nút theo trạng thái sửa
            btnLuu.Enabled = true;
            btnHuyBo.Enabled = true;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        // ===== NÚT XÓA =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào được chọn chưa
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn loại hoa cần xóa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Hỏi xác nhận xóa
            DialogResult rs = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa loại hoa này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rs == DialogResult.No)
                return;

            // Lấy ID dòng đang chọn
            int idXoa = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            // Tìm đối tượng trong CSDL
            LoaiHoa lh = context.LoaiHoa.Find(idXoa);

            if (lh != null)
            {
                context.LoaiHoa.Remove(lh);
                context.SaveChanges();

                MessageBox.Show("Xóa thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }

            // Tải lại form
            frmLoaiHoa_Load(sender, e);
        }

        // ===== NÚT LƯU =====
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu bắt buộc
            if (string.IsNullOrWhiteSpace(txtTenLoaiHoa.Text))
            {
                MessageBox.Show("Tên loại hoa không được để trống!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtTenLoaiHoa.Focus();
                return;
            }

            // 2. THÊM MỚI
            if (xuLyThem)
            {
                LoaiHoa lh = new LoaiHoa();
                lh.TenLoaiHoa = txtTenLoaiHoa.Text.Trim();

                context.LoaiHoa.Add(lh);
                context.SaveChanges();

                MessageBox.Show("Thêm mới thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            // 3. CẬP NHẬT (SỬA)
            else
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn loại sản phẩm cần sửa!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                int idSua = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                LoaiHoa lh = context.LoaiHoa.Find(idSua);

                if (lh != null)
                {
                    lh.TenLoaiHoa = txtTenLoaiHoa.Text.Trim();
                    context.SaveChanges();

                    MessageBox.Show("Cập nhật thành công!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }

            // 4. Reset trạng thái & load lại form
            xuLyThem = false;
            frmLoaiHoa_Load(sender, e);
        }

        // ===== NÚT HỦY BỎ =====
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            // Reset trạng thái xử lý
            xuLyThem = false;

            // Tắt chế độ nhập liệu
            txtTenLoaiHoa.Enabled = false;

            // Bật / tắt lại các nút như ban đầu
            btnLuu.Enabled = false;
            btnHuyBo.Enabled = false;

            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;

            // Load lại dữ liệu & binding
            frmLoaiHoa_Load(sender, e);
        }

        // ===== NÚT THOÁT =====
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
               "Bạn có chắc chắn muốn thoát không?",
               "Thoát chương trình",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // ===== NÚT NHẬP =====
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên)
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                LoaiHoa lh = new LoaiHoa();
                                lh.TenLoaiHoa = r["TenLoaiHoa"].ToString();
                                context.LoaiHoa.Add(lh);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmLoaiHoa_Load(sender, e);
                        }
                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // ===== NÚT XUẤT =====
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "LoaiHoa_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[2] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("TenLoaiHoa", typeof(string))
                    });
                    var loaiHoa = context.LoaiHoa.ToList();
                    if (loaiHoa != null)
                    {
                        foreach (var p in loaiHoa)
                            table.Rows.Add(p.ID, p.TenLoaiHoa);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LoaiHoa");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
