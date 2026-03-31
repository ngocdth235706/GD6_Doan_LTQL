using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Doan_LTQL.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;
using ClosedXML.Excel;

namespace Doan_LTQL.Forms
{
    public partial class frmNhaCungCap : Form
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
            txtTenNCC.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        // ===== LOAD FORM =====
        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<NhaCungCap> ncc = new List<NhaCungCap>();
            ncc = context.NhaCungCap.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ncc;
            txtTenNCC.DataBindings.Clear();
            txtTenNCC.DataBindings.Add("Text", bindingSource, "TenNCC", false, DataSourceUpdateMode.Never);
            dataGridView.DataSource = bindingSource;
        }

        // ===== NÚT THÊM =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenNCC.Clear();
        }

        // ===== NÚT SỬA =====
        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        // ===== NÚT LƯU =====
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp ?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    NhaCungCap ncc = new NhaCungCap();
                    ncc.TenNhaCungCap = txtTenNCC.Text;
                    context.NhaCungCap.Add(ncc);
                    context.SaveChanges();
                }
                else
                {
                    NhaCungCap ncc = context.NhaCungCap.Find(id);
                    if (ncc != null)
                    {
                        ncc.TenNhaCungCap = txtTenNCC.Text;
                        context.NhaCungCap.Update(ncc);
                        context.SaveChanges();
                    }
                }
                frmNhaCungCap_Load(sender, e);
            }
        }

        // ===== NÚT XÓA =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa nhà cung cấp ?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                NhaCungCap ncc = context.NhaCungCap.Find(id);
                if (ncc != null)
                {
                    context.NhaCungCap.Remove(ncc);
                }
                context.SaveChanges();
                frmNhaCungCap_Load(sender, e);
            }
        }

        // ===== NÚT HỦY BỎ =====
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhaCungCap_Load(sender, e);
        }

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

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

        private void groupBox2_Enter(object sender, EventArgs e)
        {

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
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);

                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());

                                firstRow = false;
                            }
                            else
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
                                NhaCungCap ncc = new NhaCungCap();
                                ncc.TenNhaCungCap = r["TenNCC"].ToString();
                                context.NhaCungCap.Add(ncc);
                            }

                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            frmNhaCungCap_Load(sender, e);
                        }

                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // ===== NÚT XUẤT =====
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "NhaCungCap_" +
                DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[2] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenNCC", typeof(string))
            });

                    var nhaCungCap = context.NhaCungCap.ToList();

                    if (nhaCungCap != null)
                    {
                        foreach (var p in nhaCungCap)
                            table.Rows.Add(p.ID, p.TenNhaCungCap);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhaCungCap");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
