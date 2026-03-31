namespace Doan_LTQL.Forms
{
    partial class frmHoa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            btnDoiAnh = new Button();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnLuu = new Button();
            picHinhAnh = new PictureBox();
            txtMoTaHoa = new TextBox();
            txtTenHoa = new TextBox();
            cboNhaCungCap = new ComboBox();
            cboPhanLoai = new ComboBox();
            lblMoTaHoa = new Label();
            lblSoLuong = new Label();
            lblDonGia = new Label();
            lblTenHoa = new Label();
            lblNhaCungCap = new Label();
            lblPhanLoai = new Label();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            PhanLoai = new DataGridViewTextBoxColumn();
            NhaCungCap = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            numSoLuong = new NumericUpDown();
            numDonGia = new NumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numDonGia);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Controls.Add(btnDoiAnh);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(txtMoTaHoa);
            groupBox1.Controls.Add(txtTenHoa);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(cboPhanLoai);
            groupBox1.Controls.Add(lblMoTaHoa);
            groupBox1.Controls.Add(lblSoLuong);
            groupBox1.Controls.Add(lblDonGia);
            groupBox1.Controls.Add(lblTenHoa);
            groupBox1.Controls.Add(lblNhaCungCap);
            groupBox1.Controls.Add(lblPhanLoai);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1082, 245);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hoa";
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Location = new Point(927, 27);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(112, 34);
            btnDoiAnh.TabIndex = 22;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(981, 188);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(95, 34);
            btnXuat.TabIndex = 21;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(880, 189);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(95, 34);
            btnNhap.TabIndex = 20;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(779, 189);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(95, 34);
            btnTimKiem.TabIndex = 19;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(678, 189);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(95, 34);
            btnThoat.TabIndex = 18;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(577, 188);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(95, 34);
            btnHuyBo.TabIndex = 17;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(375, 189);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 34);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(274, 189);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 34);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(173, 189);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 34);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(476, 188);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(95, 34);
            btnLuu.TabIndex = 13;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Location = new Point(757, 30);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(150, 146);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 12;
            picHinhAnh.TabStop = false;
            // 
            // txtMoTaHoa
            // 
            txtMoTaHoa.Location = new Point(173, 151);
            txtMoTaHoa.Name = "txtMoTaHoa";
            txtMoTaHoa.Size = new Size(415, 31);
            txtMoTaHoa.TabIndex = 9;
            // 
            // txtTenHoa
            // 
            txtTenHoa.Location = new Point(173, 113);
            txtTenHoa.Name = "txtTenHoa";
            txtTenHoa.Size = new Size(415, 31);
            txtTenHoa.TabIndex = 8;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(173, 72);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(212, 33);
            cboNhaCungCap.TabIndex = 7;
            // 
            // cboPhanLoai
            // 
            cboPhanLoai.FormattingEnabled = true;
            cboPhanLoai.Location = new Point(173, 33);
            cboPhanLoai.Name = "cboPhanLoai";
            cboPhanLoai.Size = new Size(212, 33);
            cboPhanLoai.TabIndex = 6;
            // 
            // lblMoTaHoa
            // 
            lblMoTaHoa.AutoSize = true;
            lblMoTaHoa.Location = new Point(19, 151);
            lblMoTaHoa.Name = "lblMoTaHoa";
            lblMoTaHoa.Size = new Size(121, 25);
            lblMoTaHoa.TabIndex = 5;
            lblMoTaHoa.Text = "Mô tả hoa (*):";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(410, 36);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(112, 25);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số lượng (*):";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(410, 75);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(102, 25);
            lblDonGia.TabIndex = 3;
            lblDonGia.Text = "Đơn giá (*):";
            // 
            // lblTenHoa
            // 
            lblTenHoa.AutoSize = true;
            lblTenHoa.Location = new Point(19, 116);
            lblTenHoa.Name = "lblTenHoa";
            lblTenHoa.Size = new Size(100, 25);
            lblTenHoa.TabIndex = 2;
            lblTenHoa.Text = "Tên hoa (*):";
            // 
            // lblNhaCungCap
            // 
            lblNhaCungCap.AutoSize = true;
            lblNhaCungCap.Location = new Point(19, 75);
            lblNhaCungCap.Name = "lblNhaCungCap";
            lblNhaCungCap.Size = new Size(148, 25);
            lblNhaCungCap.TabIndex = 1;
            lblNhaCungCap.Text = "Nhà cung cấp (*):";
            // 
            // lblPhanLoai
            // 
            lblPhanLoai.AutoSize = true;
            lblPhanLoai.Location = new Point(19, 36);
            lblPhanLoai.Name = "lblPhanLoai";
            lblPhanLoai.Size = new Size(111, 25);
            lblPhanLoai.TabIndex = 0;
            lblPhanLoai.Text = "Phân loại (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(12, 263);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1082, 274);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hoa";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, PhanLoai, NhaCungCap, SoLuong, DonGia, HinhAnh });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 27);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1076, 244);
            dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 50F;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            // 
            // PhanLoai
            // 
            PhanLoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            PhanLoai.DataPropertyName = "PhanLoai";
            PhanLoai.HeaderText = "Phân loại";
            PhanLoai.MinimumWidth = 8;
            PhanLoai.Name = "PhanLoai";
            // 
            // NhaCungCap
            // 
            NhaCungCap.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            NhaCungCap.DataPropertyName = "NhaCungCap";
            NhaCungCap.HeaderText = "Nhà cung cấp";
            NhaCungCap.MinimumWidth = 8;
            NhaCungCap.Name = "NhaCungCap";
            // 
            // SoLuong
            // 
            SoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            SoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            SoLuong.DefaultCellStyle = dataGridViewCellStyle3;
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 8;
            SoLuong.Name = "SoLuong";
            // 
            // DonGia
            // 
            DonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            DonGia.DefaultCellStyle = dataGridViewCellStyle4;
            DonGia.HeaderText = "Đơn giá";
            DonGia.MinimumWidth = 8;
            DonGia.Name = "DonGia";
            // 
            // HinhAnh
            // 
            HinhAnh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.MinimumWidth = 8;
            HinhAnh.Name = "HinhAnh";
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(528, 36);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(180, 31);
            numSoLuong.TabIndex = 23;
            numSoLuong.ThousandsSeparator = true;
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(528, 73);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(180, 31);
            numDonGia.TabIndex = 24;
            numDonGia.ThousandsSeparator = true;
            // 
            // frmHoa
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 549);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmHoa";
            Text = "Hoa";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblMoTaHoa;
        private Label lblSoLuong;
        private Label lblDonGia;
        private Label lblTenHoa;
        private Label lblNhaCungCap;
        private Label lblPhanLoai;
        private Button btnDoiAnh;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnLuu;
        private PictureBox picHinhAnh;
        private TextBox txtMoTaHoa;
        private TextBox txtTenHoa;
        private ComboBox cboNhaCungCap;
        private ComboBox cboPhanLoai;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn PhanLoai;
        private DataGridViewTextBoxColumn NhaCungCap;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewImageColumn HinhAnh;
        private NumericUpDown numDonGia;
        private NumericUpDown numSoLuong;
    }
}