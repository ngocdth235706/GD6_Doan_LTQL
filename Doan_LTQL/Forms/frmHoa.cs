using Doan_LTQL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using ClosedXML.Excel;  

namespace Doan_LTQL.Forms
{
    public partial class frmHoa : Form
    {
        Doan_LTQLDbContext context = new Doan_LTQLDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã khách hàng (dùng cho Sửa và Xóa)
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Images");

        public frmHoa()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
                btnLuu.Enabled = giaTri;
                btnHuyBo.Enabled = giaTri;
                cboNhaCungCap.Enabled = giaTri;
                cboPhanLoai.Enabled = giaTri;
                txtTenHoa.Enabled = giaTri;
                numSoLuong.Enabled = giaTri;
                numDonGia.Enabled = giaTri;
                txtMoTaHoa.Enabled = giaTri;
                picHinhAnh.Enabled = giaTri;             
                btnThem.Enabled = !giaTri;
                btnDoiAnh.Enabled = giaTri;
                btnSua.Enabled = !giaTri;
                btnXoa.Enabled = !giaTri;
                btnTimKiem.Enabled = !giaTri;
                btnNhap.Enabled = !giaTri;
                btnXuat.Enabled = !giaTri;//
        }
        public void LayLoaiHoaVaoComboBox()
        {
            cboPhanLoai.DataSource = context.LoaiHoa.ToList();
            cboPhanLoai.ValueMember = "ID";
            cboPhanLoai.DisplayMember = "TenLoaiHoa";
        }
        public void LayNhaCungCapVaoComboBox()
        {
            cboNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboNhaCungCap.ValueMember = "ID";
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
        }

        private void frmHoa_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiHoaVaoComboBox();
            LayNhaCungCapVaoComboBox();
            dataGridView1.AutoGenerateColumns = false;
            List<DanhSachHoa> h = new List<DanhSachHoa>();
            h = context.Hoa.Select(r => new DanhSachHoa
            {
                ID = r.ID,
                LoaiHoaID = r.LoaiHoaID,
                TenLoai = r.LoaiHoa.TenLoaiHoa,
                NhaCungCapID = r.NhaCungCapID,
                TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                TenHoa = r.TenHoa,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = h;
            cboPhanLoai.DataBindings.Clear();
            cboPhanLoai.DataBindings.Add("SelectedValue", bindingSource, "LoaiHoaID", false, DataSourceUpdateMode.Never);
            cboNhaCungCap.DataBindings.Clear();
            cboNhaCungCap.DataBindings.Add("SelectedValue", bindingSource, "NhaCungCapID", false, DataSourceUpdateMode.Never);
            txtTenHoa.DataBindings.Clear();
            txtTenHoa.DataBindings.Add("Text", bindingSource, "TenHoa", false, DataSourceUpdateMode.Never);
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);
            txtMoTaHoa.DataBindings.Clear();
            txtMoTaHoa.DataBindings.Add("Text", bindingSource, "MoTaHoa", false, DataSourceUpdateMode.Never);
            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);
            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {

                e.Value = Path.Combine(imagesFolder, e.Value.ToString());
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView1.DataSource = bindingSource;
        }
        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "HinhAnh")
            {
                Image image = Image.FromFile(Path.Combine(imagesFolder, e.Value.ToString()));
                image = new Bitmap(image, 24, 24);
                e.Value = image;
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";

            saveFileDialog.FileName =
                "Hoa_" +
                DateTime.Now.ToShortDateString().Replace("/", "_") +
                ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[8]
                    {
                new DataColumn("ID", typeof(int)),
                new DataColumn("NhaCungCapID", typeof(int)),
                new DataColumn("LoaiHoaID", typeof(int)),
                new DataColumn("TenHoa", typeof(string)),
                new DataColumn("DonGia", typeof(int)),
                new DataColumn("SoLuong", typeof(int)),
                new DataColumn("HinhAnh", typeof(string)),
                new DataColumn("MoTaHoa", typeof(string))
                    });

                    var hoa = context.Hoa.ToList();

                    foreach (var p in hoa)
                    {
                        table.Rows.Add(
                            p.ID,
                            p.NhaCungCapID,
                            p.LoaiHoaID,
                            p.TenHoa,
                            p.DonGia,
                            p.SoLuong,
                            p.HinhAnh,
                            p.MoTa
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "Hoa");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công.",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboPhanLoai.Text = "";
            cboNhaCungCap.Text = "";
            txtTenHoa.Clear();
            txtMoTaHoa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboPhanLoai.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboNhaCungCap.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenHoa.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    Hoa h = new Hoa();
                    context.Hoa.Add(h);
                    context.SaveChanges();
                }
                else
                {
                    Hoa h = context.Hoa.Find(id);
                    if (h != null)
                    {
                        context.Hoa.Update(h);
                        context.SaveChanges();
                    }
                }
                frmHoa_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmHoa_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh hoa";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                string ext = Path.GetExtension(openFileDialog.FileName);
                string fileSavePath = Path.Combine(imagesFolder, fileName + ext);
                File.Copy(openFileDialog.FileName, fileSavePath, true);
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
                Hoa h = context.Hoa.Find(id);

                h.HinhAnh = fileName + ext;
                context.Hoa.Update(h);
                context.SaveChanges();
                frmHoa_Load(sender, e);
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); ;
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";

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
                                Hoa h = new Hoa();

                                h.NhaCungCapID = Convert.ToInt32(r["NhaCungCapID"]);
                                h.LoaiHoaID = Convert.ToInt32(r["LoaiHoaID"]);
                                h.TenHoa = r["TenHoa"].ToString();
                                h.DonGia = Convert.ToInt32(r["DonGia"]);
                                h.SoLuong = Convert.ToInt32(r["SoLuong"]);
                                h.HinhAnh = r["HinhAnh"].ToString();
                                h.MoTa = r["MoTaHoa"].ToString();

                                context.Hoa.Add(h);
                            }

                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            frmHoa_Load(sender, e);
                        }

                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
