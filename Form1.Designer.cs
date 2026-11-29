using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyCoSoVatChat
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void loadData()
        {
            string sql = @"
        SELECT
            c.Ma,
            c.Ten,
            c.MaLoai,
            l.TenLoai AS Loai,
            c.PhongKhuVuc,
            c.SoLuong,
            c.TinhTrang,
            c.NgayNhap,
            c.GhiChu
        FROM CoSoVatChat c
        INNER JOIN LoaiCoSoVatChat l
            ON c.MaLoai = l.MaLoai
        ORDER BY c.Ma";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCosovatchat.DataSource = dt;
                }
                if (dgvCosovatchat.Columns.Contains("MaLoai"))
                {
                    dgvCosovatchat.Columns["MaLoai"].Visible = false;
                }

                if (dgvCosovatchat.Columns.Contains("NgayNhap"))
                {
                    dgvCosovatchat.Columns["NgayNhap"]
                        .DefaultCellStyle.Format = "yyyy-MM-dd";
                }

                dgvCosovatchat.ClearSelection();
                dgvCosovatchat.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }

            dgvCosovatchat.ClearSelection();
            dgvCosovatchat.CurrentCell = null;
            if (dgvCosovatchat.Columns.Contains("colNgaynhap"))
            {
                dgvCosovatchat.Columns["colNgaynhap"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
        }

        private void loadLoai()
        {
            string sql = @"select maloai,tenloai from loaicosovatchat order by maloai asc";
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cboLoai.DataSource = dt;
                    cboLoai.DisplayMember = "TenLoai";
                    cboLoai.ValueMember = "MaLoai";
                    cboLoai.SelectedIndex = -1;
                }
            }
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            flpMenu = new FlowLayoutPanel();
            btnDanhSach = new Button();
            btnThem = new Button();
            btnCapnhat = new Button();
            btnXoa = new Button();
            btnThemloai = new Button();
            btnTrangThai = new Button();
            btnNhapexcel = new Button();
            btnXuatExcel = new Button();
            btnnewuser = new Button();
            btnPheDuyetMK = new Button();
            pnlSidebarBottom = new Panel();
            btnDongmain = new Button();
            pnlSidebarTop = new Panel();
            lblBrandIcon = new Label();
            lblBrand = new Label();
            pnlMain = new Panel();
            panel2 = new Panel();
            dgvCosovatchat = new DataGridView();
            colma = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colLoai = new DataGridViewTextBoxColumn();
            colPhong = new DataGridViewTextBoxColumn();
            ColSoluong = new DataGridViewTextBoxColumn();
            colTinhtrang = new DataGridViewTextBoxColumn();
            ColNgaynhap = new DataGridViewTextBoxColumn();
            ColGhichu = new DataGridViewTextBoxColumn();
            panel3 = new Panel();
            tlpInputs = new TableLayoutPanel();
            label13 = new Label();
            txtMa = new TextBox();
            label9 = new Label();
            txtTen = new TextBox();
            label8 = new Label();
            cboLoai = new ComboBox();
            label7 = new Label();
            txtPhong = new TextBox();
            label6 = new Label();
            txtSoluong = new TextBox();
            label5 = new Label();
            cboTinhtrang = new ComboBox();
            label4 = new Label();
            txtNgaynhap = new TextBox();
            label3 = new Label();
            txtGhichu = new TextBox();
            flpDetailButtons = new FlowLayoutPanel();
            btnThoat = new Button();
            btnLuu = new Button();
            btnLamtrong = new Button();
            label2 = new Label();
            pnlSearch = new Panel();
            tlpSearch = new TableLayoutPanel();
            txtTimkiem = new TextBox();
            btnTimkiem = new Button();
            btnLoadtable = new Button();
            panel1 = new Panel();
            label1 = new Label();
            label12 = new Label();
            label10 = new Label();
            label11 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            notifyIcon1 = new NotifyIcon(components);
            notifyIcon2 = new NotifyIcon(components);
            notifyIcon3 = new NotifyIcon(components);
            imageList1 = new ImageList(components);
            sqlDataAdapter1 = new SqlDataAdapter();
            pnlSidebar.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlSidebarTop.SuspendLayout();
            pnlMain.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCosovatchat).BeginInit();
            panel3.SuspendLayout();
            tlpInputs.SuspendLayout();
            flpDetailButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            tlpSearch.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(20, 38, 60);
            pnlSidebar.Controls.Add(flpMenu);
            pnlSidebar.Controls.Add(pnlSidebarBottom);
            pnlSidebar.Controls.Add(pnlSidebarTop);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(245, 820);
            pnlSidebar.TabIndex = 0;
            // 
            // flpMenu
            // 
            flpMenu.Controls.Add(btnDanhSach);
            flpMenu.Controls.Add(btnThem);
            flpMenu.Controls.Add(btnCapnhat);
            flpMenu.Controls.Add(btnXoa);
            flpMenu.Controls.Add(btnThemloai);
            flpMenu.Controls.Add(btnTrangThai);
            flpMenu.Controls.Add(btnNhapexcel);
            flpMenu.Controls.Add(btnXuatExcel);
            flpMenu.Controls.Add(btnnewuser);
            flpMenu.Controls.Add(btnPheDuyetMK);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 132);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(14, 10, 14, 10);
            flpMenu.Size = new Size(245, 616);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            flpMenu.Paint += flpMenu_Paint;
            // 
            // btnDanhSach
            // 
            btnDanhSach.BackColor = Color.FromArgb(34, 58, 88);
            btnDanhSach.Cursor = Cursors.Hand;
            btnDanhSach.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnDanhSach.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 72, 106);
            btnDanhSach.FlatStyle = FlatStyle.Flat;
            btnDanhSach.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDanhSach.ForeColor = Color.White;
            btnDanhSach.Location = new Point(14, 10);
            btnDanhSach.Margin = new Padding(0, 0, 0, 10);
            btnDanhSach.Name = "btnDanhSach";
            btnDanhSach.Padding = new Padding(14, 0, 0, 0);
            btnDanhSach.Size = new Size(228, 46);
            btnDanhSach.TabIndex = 0;
            btnDanhSach.Text = "🏢   Danh sách CSVC";
            btnDanhSach.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhSach.UseVisualStyleBackColor = false;
            btnDanhSach.Click += btnLoadtable_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(20, 38, 60);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(14, 66);
            btnThem.Margin = new Padding(0, 0, 0, 10);
            btnThem.Name = "btnThem";
            btnThem.Padding = new Padding(14, 0, 0, 0);
            btnThem.Size = new Size(228, 46);
            btnThem.TabIndex = 1;
            btnThem.Text = "➕   Thêm mới";
            btnThem.TextAlign = ContentAlignment.MiddleLeft;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnCapnhat
            // 
            btnCapnhat.BackColor = Color.FromArgb(20, 38, 60);
            btnCapnhat.Cursor = Cursors.Hand;
            btnCapnhat.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnCapnhat.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnCapnhat.FlatStyle = FlatStyle.Flat;
            btnCapnhat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCapnhat.ForeColor = Color.White;
            btnCapnhat.Location = new Point(14, 122);
            btnCapnhat.Margin = new Padding(0, 0, 0, 10);
            btnCapnhat.Name = "btnCapnhat";
            btnCapnhat.Padding = new Padding(14, 0, 0, 0);
            btnCapnhat.Size = new Size(228, 46);
            btnCapnhat.TabIndex = 2;
            btnCapnhat.Text = "📝   Cập nhật";
            btnCapnhat.TextAlign = ContentAlignment.MiddleLeft;
            btnCapnhat.UseVisualStyleBackColor = false;
            btnCapnhat.Click += btnCapnhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(20, 38, 60);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(14, 178);
            btnXoa.Margin = new Padding(0, 0, 0, 10);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(14, 0, 0, 0);
            btnXoa.Size = new Size(228, 46);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "🗑   Xóa";
            btnXoa.TextAlign = ContentAlignment.MiddleLeft;
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThemloai
            // 
            btnThemloai.BackColor = Color.FromArgb(20, 38, 60);
            btnThemloai.Cursor = Cursors.Hand;
            btnThemloai.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnThemloai.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnThemloai.FlatStyle = FlatStyle.Flat;
            btnThemloai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThemloai.ForeColor = Color.White;
            btnThemloai.Location = new Point(14, 234);
            btnThemloai.Margin = new Padding(0, 0, 0, 10);
            btnThemloai.Name = "btnThemloai";
            btnThemloai.Padding = new Padding(14, 0, 0, 0);
            btnThemloai.Size = new Size(228, 46);
            btnThemloai.TabIndex = 4;
            btnThemloai.Text = "🏷   Quản lý loại";
            btnThemloai.TextAlign = ContentAlignment.MiddleLeft;
            btnThemloai.UseVisualStyleBackColor = false;
            btnThemloai.Click += btnThemloai_Click;
            // 
            // btnTrangThai
            // 
            btnTrangThai.BackColor = Color.FromArgb(20, 38, 60);
            btnTrangThai.Cursor = Cursors.Hand;
            btnTrangThai.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnTrangThai.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnTrangThai.FlatStyle = FlatStyle.Flat;
            btnTrangThai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTrangThai.ForeColor = Color.White;
            btnTrangThai.Location = new Point(14, 290);
            btnTrangThai.Margin = new Padding(0, 0, 0, 10);
            btnTrangThai.Name = "btnTrangThai";
            btnTrangThai.Padding = new Padding(14, 0, 0, 0);
            btnTrangThai.Size = new Size(228, 46);
            btnTrangThai.TabIndex = 9;
            btnTrangThai.Text = "🛠   Quản lý trạng thái";
            btnTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangThai.UseVisualStyleBackColor = false;
            btnTrangThai.Click += btnTrangThai_Click;
            // 
            // btnNhapexcel
            // 
            btnNhapexcel.BackColor = Color.FromArgb(20, 38, 60);
            btnNhapexcel.Cursor = Cursors.Hand;
            btnNhapexcel.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnNhapexcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnNhapexcel.FlatStyle = FlatStyle.Flat;
            btnNhapexcel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNhapexcel.ForeColor = Color.White;
            btnNhapexcel.Location = new Point(14, 346);
            btnNhapexcel.Margin = new Padding(0, 0, 0, 10);
            btnNhapexcel.Name = "btnNhapexcel";
            btnNhapexcel.Padding = new Padding(14, 0, 0, 0);
            btnNhapexcel.Size = new Size(228, 46);
            btnNhapexcel.TabIndex = 5;
            btnNhapexcel.Text = "📊   Nhập Excel";
            btnNhapexcel.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapexcel.UseVisualStyleBackColor = false;
            btnNhapexcel.Click += button2_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.FromArgb(20, 38, 60);
            btnXuatExcel.Cursor = Cursors.Hand;
            btnXuatExcel.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnXuatExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXuatExcel.ForeColor = Color.White;
            btnXuatExcel.Location = new Point(14, 402);
            btnXuatExcel.Margin = new Padding(0, 0, 0, 10);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Padding = new Padding(14, 0, 0, 0);
            btnXuatExcel.Size = new Size(228, 46);
            btnXuatExcel.TabIndex = 7;
            btnXuatExcel.Text = "📤   Xuất Excel";
            btnXuatExcel.TextAlign = ContentAlignment.MiddleLeft;
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += button1_Click_1;
            // 
            // btnnewuser
            // 
            btnnewuser.BackColor = Color.FromArgb(20, 38, 60);
            btnnewuser.Cursor = Cursors.Hand;
            btnnewuser.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnnewuser.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnnewuser.FlatStyle = FlatStyle.Flat;
            btnnewuser.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnnewuser.ForeColor = Color.White;
            btnnewuser.Location = new Point(14, 458);
            btnnewuser.Margin = new Padding(0, 0, 0, 10);
            btnnewuser.Name = "btnnewuser";
            btnnewuser.Padding = new Padding(14, 0, 0, 0);
            btnnewuser.Size = new Size(228, 46);
            btnnewuser.TabIndex = 6;
            btnnewuser.Text = "👤   Quản lý tài khoản";
            btnnewuser.TextAlign = ContentAlignment.MiddleLeft;
            btnnewuser.UseVisualStyleBackColor = false;
            btnnewuser.Click += btnnewuser_Click;
            // 
            // btnPheDuyetMK
            // 
            btnPheDuyetMK.BackColor = Color.FromArgb(20, 38, 60);
            btnPheDuyetMK.Cursor = Cursors.Hand;
            btnPheDuyetMK.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnPheDuyetMK.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnPheDuyetMK.FlatStyle = FlatStyle.Flat;
            btnPheDuyetMK.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnPheDuyetMK.ForeColor = Color.White;
            btnPheDuyetMK.Location = new Point(14, 514);
            btnPheDuyetMK.Margin = new Padding(0, 0, 0, 10);
            btnPheDuyetMK.Name = "btnPheDuyetMK";
            btnPheDuyetMK.Padding = new Padding(14, 0, 0, 0);
            btnPheDuyetMK.Size = new Size(228, 46);
            btnPheDuyetMK.TabIndex = 8;
            btnPheDuyetMK.Text = "🔔   Phê duyệt MK";
            btnPheDuyetMK.TextAlign = ContentAlignment.MiddleLeft;
            btnPheDuyetMK.UseVisualStyleBackColor = false;
            btnPheDuyetMK.Click += btnPheDuyetMK_Click;
            // 
            // pnlSidebarBottom
            // 
            pnlSidebarBottom.Controls.Add(btnDongmain);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Location = new Point(0, 748);
            pnlSidebarBottom.Name = "pnlSidebarBottom";
            pnlSidebarBottom.Padding = new Padding(14, 10, 14, 14);
            pnlSidebarBottom.Size = new Size(245, 72);
            pnlSidebarBottom.TabIndex = 1;
            // 
            // btnDongmain
            // 
            btnDongmain.BackColor = Color.FromArgb(20, 38, 60);
            btnDongmain.Cursor = Cursors.Hand;
            btnDongmain.Dock = DockStyle.Fill;
            btnDongmain.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnDongmain.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDongmain.FlatStyle = FlatStyle.Flat;
            btnDongmain.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDongmain.ForeColor = Color.White;
            btnDongmain.Location = new Point(14, 10);
            btnDongmain.Margin = new Padding(0);
            btnDongmain.Name = "btnDongmain";
            btnDongmain.Size = new Size(217, 48);
            btnDongmain.TabIndex = 0;
            btnDongmain.Text = "🚪   Đóng";
            btnDongmain.UseVisualStyleBackColor = false;
            btnDongmain.Click += btnDongmain_Click;
            // 
            // pnlSidebarTop
            // 
            pnlSidebarTop.Controls.Add(lblBrandIcon);
            pnlSidebarTop.Controls.Add(lblBrand);
            pnlSidebarTop.Dock = DockStyle.Top;
            pnlSidebarTop.Location = new Point(0, 0);
            pnlSidebarTop.Name = "pnlSidebarTop";
            pnlSidebarTop.Padding = new Padding(12, 20, 12, 10);
            pnlSidebarTop.Size = new Size(245, 132);
            pnlSidebarTop.TabIndex = 2;
            // 
            // lblBrandIcon
            // 
            lblBrandIcon.Font = new Font("Segoe UI Emoji", 38F);
            lblBrandIcon.ForeColor = Color.White;
            lblBrandIcon.Location = new Point(70, 0);
            lblBrandIcon.Name = "lblBrandIcon";
            lblBrandIcon.Size = new Size(87, 86);
            lblBrandIcon.TabIndex = 1;
            lblBrandIcon.Text = "🏫";
            lblBrandIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(12, 20);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(221, 102);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "QUẢN LÝ CSVC";
            lblBrand.TextAlign = ContentAlignment.BottomCenter;
            lblBrand.Click += lblBrand_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panel2);
            pnlMain.Controls.Add(panel3);
            pnlMain.Controls.Add(pnlSearch);
            pnlMain.Controls.Add(panel1);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(245, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(1115, 820);
            pnlMain.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dgvCosovatchat);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(18, 142);
            panel2.Name = "panel2";
            panel2.Size = new Size(1079, 389);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // dgvCosovatchat
            // 
            dgvCosovatchat.AllowUserToAddRows = false;
            dgvCosovatchat.AllowUserToDeleteRows = false;
            dgvCosovatchat.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvCosovatchat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCosovatchat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCosovatchat.BackgroundColor = Color.White;
            dgvCosovatchat.BorderStyle = BorderStyle.None;
            dgvCosovatchat.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCosovatchat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCosovatchat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCosovatchat.ColumnHeadersHeight = 38;
            dgvCosovatchat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCosovatchat.Columns.AddRange(new DataGridViewColumn[] { colma, colTen, colLoai, colPhong, ColSoluong, colTinhtrang, ColNgaynhap, ColGhichu });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCosovatchat.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCosovatchat.Dock = DockStyle.Fill;
            dgvCosovatchat.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvCosovatchat.EnableHeadersVisualStyles = false;
            dgvCosovatchat.GridColor = Color.FromArgb(226, 232, 240);
            dgvCosovatchat.Location = new Point(0, 0);
            dgvCosovatchat.MultiSelect = false;
            dgvCosovatchat.Name = "dgvCosovatchat";
            dgvCosovatchat.ReadOnly = true;
            dgvCosovatchat.RowHeadersVisible = false;
            dgvCosovatchat.RowHeadersWidth = 51;
            dgvCosovatchat.RowTemplate.Height = 34;
            dgvCosovatchat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCosovatchat.Size = new Size(1077, 387);
            dgvCosovatchat.TabIndex = 1;
            dgvCosovatchat.CellClick += dgvCosovatchat_CellClick;
            dgvCosovatchat.CellContentClick += dgvCosovatchat_CellContentClick;
            // 
            // colma
            // 
            colma.DataPropertyName = "ma";
            colma.FillWeight = 60F;
            colma.HeaderText = "Mã";
            colma.MinimumWidth = 6;
            colma.Name = "colma";
            colma.ReadOnly = true;
            colma.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTen
            // 
            colTen.DataPropertyName = "ten";
            colTen.FillWeight = 120F;
            colTen.HeaderText = "Tên cơ sở";
            colTen.MinimumWidth = 6;
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            colTen.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colLoai
            // 
            colLoai.DataPropertyName = "loai";
            colLoai.FillWeight = 90F;
            colLoai.HeaderText = "Loại";
            colLoai.MinimumWidth = 6;
            colLoai.Name = "colLoai";
            colLoai.ReadOnly = true;
            colLoai.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPhong
            // 
            colPhong.DataPropertyName = "phongkhuvuc";
            colPhong.HeaderText = "Phòng / Khu vực";
            colPhong.MinimumWidth = 6;
            colPhong.Name = "colPhong";
            colPhong.ReadOnly = true;
            colPhong.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColSoluong
            // 
            ColSoluong.DataPropertyName = "soluong";
            ColSoluong.FillWeight = 65F;
            ColSoluong.HeaderText = "Số lượng";
            ColSoluong.MinimumWidth = 6;
            ColSoluong.Name = "ColSoluong";
            ColSoluong.ReadOnly = true;
            ColSoluong.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTinhtrang
            // 
            colTinhtrang.DataPropertyName = "tinhtrang";
            colTinhtrang.FillWeight = 95F;
            colTinhtrang.HeaderText = "Tình trạng";
            colTinhtrang.MinimumWidth = 6;
            colTinhtrang.Name = "colTinhtrang";
            colTinhtrang.ReadOnly = true;
            colTinhtrang.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColNgaynhap
            // 
            ColNgaynhap.DataPropertyName = "ngaynhap";
            ColNgaynhap.FillWeight = 85F;
            ColNgaynhap.HeaderText = "Ngày nhập";
            ColNgaynhap.MinimumWidth = 6;
            ColNgaynhap.Name = "ColNgaynhap";
            ColNgaynhap.ReadOnly = true;
            ColNgaynhap.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColGhichu
            // 
            ColGhichu.DataPropertyName = "ghichu";
            ColGhichu.FillWeight = 110F;
            ColGhichu.HeaderText = "Ghi chú";
            ColGhichu.MinimumWidth = 6;
            ColGhichu.Name = "ColGhichu";
            ColGhichu.ReadOnly = true;
            ColGhichu.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(228, 234, 242);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(tlpInputs);
            panel3.Controls.Add(flpDetailButtons);
            panel3.Controls.Add(label2);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(18, 531);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(18, 10, 18, 12);
            panel3.Size = new Size(1079, 275);
            panel3.TabIndex = 3;
            panel3.Paint += panel3_Paint;
            // 
            // tlpInputs
            // 
            tlpInputs.ColumnCount = 4;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInputs.Controls.Add(label13, 0, 0);
            tlpInputs.Controls.Add(txtMa, 1, 0);
            tlpInputs.Controls.Add(label9, 0, 1);
            tlpInputs.Controls.Add(txtTen, 1, 1);
            tlpInputs.Controls.Add(label8, 0, 2);
            tlpInputs.Controls.Add(cboLoai, 1, 2);
            tlpInputs.Controls.Add(label7, 0, 3);
            tlpInputs.Controls.Add(txtPhong, 1, 3);
            tlpInputs.Controls.Add(label6, 2, 0);
            tlpInputs.Controls.Add(txtSoluong, 3, 0);
            tlpInputs.Controls.Add(label5, 2, 1);
            tlpInputs.Controls.Add(cboTinhtrang, 3, 1);
            tlpInputs.Controls.Add(label4, 2, 2);
            tlpInputs.Controls.Add(txtNgaynhap, 3, 2);
            tlpInputs.Controls.Add(label3, 2, 3);
            tlpInputs.Controls.Add(txtGhichu, 3, 3);
            tlpInputs.Dock = DockStyle.Fill;
            tlpInputs.Location = new Point(18, 42);
            tlpInputs.Name = "tlpInputs";
            tlpInputs.RowCount = 4;
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.Size = new Size(1041, 175);
            tlpInputs.TabIndex = 1;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Left;
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label13.ForeColor = Color.FromArgb(30, 41, 59);
            label13.Location = new Point(3, 10);
            label13.Name = "label13";
            label13.Size = new Size(35, 23);
            label13.TabIndex = 0;
            label13.Text = "Mã";
            label13.Click += label13_Click;
            // 
            // txtMa
            // 
            txtMa.BackColor = Color.FromArgb(241, 245, 249);
            txtMa.Dock = DockStyle.Fill;
            txtMa.Font = new Font("Segoe UI", 10F);
            txtMa.Location = new Point(143, 6);
            txtMa.Margin = new Padding(3, 6, 28, 6);
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(362, 30);
            txtMa.TabIndex = 1;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(30, 41, 59);
            label9.Location = new Point(3, 53);
            label9.Name = "label9";
            label9.Size = new Size(84, 23);
            label9.TabIndex = 2;
            label9.Text = "Tên cơ sở";
            label9.Click += label9_Click;
            // 
            // txtTen
            // 
            txtTen.Dock = DockStyle.Fill;
            txtTen.Font = new Font("Segoe UI", 10F);
            txtTen.Location = new Point(143, 49);
            txtTen.Margin = new Padding(3, 6, 28, 6);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(362, 30);
            txtTen.TabIndex = 3;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(30, 41, 59);
            label8.Location = new Point(3, 96);
            label8.Name = "label8";
            label8.Size = new Size(43, 23);
            label8.TabIndex = 4;
            label8.Text = "Loại";
            // 
            // cboLoai
            // 
            cboLoai.Dock = DockStyle.Fill;
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.Font = new Font("Segoe UI", 10F);
            cboLoai.FormattingEnabled = true;
            cboLoai.Location = new Point(143, 92);
            cboLoai.Margin = new Padding(3, 6, 28, 6);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(362, 31);
            cboLoai.TabIndex = 5;
            cboLoai.SelectedIndexChanged += cboPhong_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(30, 41, 59);
            label7.Location = new Point(3, 129);
            label7.Name = "label7";
            label7.Size = new Size(115, 46);
            label7.TabIndex = 6;
            label7.Text = "Phòng / Khu vực";
            // 
            // txtPhong
            // 
            txtPhong.Dock = DockStyle.Fill;
            txtPhong.Font = new Font("Segoe UI", 10F);
            txtPhong.Location = new Point(143, 135);
            txtPhong.Margin = new Padding(3, 6, 28, 6);
            txtPhong.Name = "txtPhong";
            txtPhong.Size = new Size(362, 30);
            txtPhong.TabIndex = 7;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(30, 41, 59);
            label6.Location = new Point(536, 10);
            label6.Name = "label6";
            label6.Size = new Size(83, 23);
            label6.TabIndex = 8;
            label6.Text = "Số lượng";
            // 
            // txtSoluong
            // 
            txtSoluong.Dock = DockStyle.Fill;
            txtSoluong.Font = new Font("Segoe UI", 10F);
            txtSoluong.Location = new Point(651, 6);
            txtSoluong.Margin = new Padding(3, 6, 3, 6);
            txtSoluong.Name = "txtSoluong";
            txtSoluong.Size = new Size(387, 30);
            txtSoluong.TabIndex = 9;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(30, 41, 59);
            label5.Location = new Point(536, 53);
            label5.Name = "label5";
            label5.Size = new Size(94, 23);
            label5.TabIndex = 10;
            label5.Text = "Tình trạng";
            label5.Click += label5_Click;
            // 
            // cboTinhtrang
            // 
            cboTinhtrang.Dock = DockStyle.Fill;
            cboTinhtrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhtrang.Font = new Font("Segoe UI", 10F);
            cboTinhtrang.FormattingEnabled = true;
            cboTinhtrang.Items.AddRange(new object[] { "Đang sử dụng", "Cần sửa chữa", "Hỏng", "Thanh lý" });
            cboTinhtrang.Location = new Point(651, 49);
            cboTinhtrang.Margin = new Padding(3, 6, 3, 6);
            cboTinhtrang.Name = "cboTinhtrang";
            cboTinhtrang.Size = new Size(387, 31);
            cboTinhtrang.TabIndex = 11;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 41, 59);
            label4.Location = new Point(536, 96);
            label4.Name = "label4";
            label4.Size = new Size(97, 23);
            label4.TabIndex = 12;
            label4.Text = "Ngày nhập";
            // 
            // txtNgaynhap
            // 
            txtNgaynhap.BackColor = Color.FromArgb(241, 245, 249);
            txtNgaynhap.Dock = DockStyle.Fill;
            txtNgaynhap.Font = new Font("Segoe UI", 10F);
            txtNgaynhap.Location = new Point(651, 92);
            txtNgaynhap.Margin = new Padding(3, 6, 3, 6);
            txtNgaynhap.Name = "txtNgaynhap";
            txtNgaynhap.Size = new Size(387, 30);
            txtNgaynhap.TabIndex = 13;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(536, 140);
            label3.Name = "label3";
            label3.Size = new Size(70, 23);
            label3.TabIndex = 14;
            label3.Text = "Ghi chú";
            label3.Click += label3_Click;
            // 
            // txtGhichu
            // 
            txtGhichu.Dock = DockStyle.Fill;
            txtGhichu.Font = new Font("Segoe UI", 10F);
            txtGhichu.Location = new Point(651, 135);
            txtGhichu.Margin = new Padding(3, 6, 3, 6);
            txtGhichu.Name = "txtGhichu";
            txtGhichu.Size = new Size(387, 30);
            txtGhichu.TabIndex = 15;
            // 
            // flpDetailButtons
            // 
            flpDetailButtons.Controls.Add(btnThoat);
            flpDetailButtons.Controls.Add(btnLuu);
            flpDetailButtons.Controls.Add(btnLamtrong);
            flpDetailButtons.Dock = DockStyle.Bottom;
            flpDetailButtons.FlowDirection = FlowDirection.RightToLeft;
            flpDetailButtons.Location = new Point(18, 217);
            flpDetailButtons.Name = "flpDetailButtons";
            flpDetailButtons.Padding = new Padding(0, 6, 0, 0);
            flpDetailButtons.Size = new Size(1041, 44);
            flpDetailButtons.TabIndex = 2;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(108, 122, 137);
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(939, 6);
            btnThoat.Margin = new Padding(10, 0, 0, 0);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(102, 36);
            btnThoat.TabIndex = 23;
            btnThoat.Text = "Hủy";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(37, 117, 212);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(827, 6);
            btnLuu.Margin = new Padding(10, 0, 0, 0);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(102, 36);
            btnLuu.TabIndex = 24;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnLamtrong
            // 
            btnLamtrong.BackColor = Color.FromArgb(71, 85, 105);
            btnLamtrong.Cursor = Cursors.Hand;
            btnLamtrong.FlatAppearance.BorderSize = 0;
            btnLamtrong.FlatStyle = FlatStyle.Flat;
            btnLamtrong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamtrong.ForeColor = Color.White;
            btnLamtrong.Location = new Point(707, 6);
            btnLamtrong.Margin = new Padding(10, 0, 0, 0);
            btnLamtrong.Name = "btnLamtrong";
            btnLamtrong.Size = new Size(110, 36);
            btnLamtrong.TabIndex = 22;
            btnLamtrong.Text = "Làm trống";
            btnLamtrong.UseVisualStyleBackColor = false;
            btnLamtrong.Click += btnLamtrong_Click;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(15, 23, 42);
            label2.Location = new Point(18, 10);
            label2.Name = "label2";
            label2.Size = new Size(1041, 32);
            label2.TabIndex = 0;
            label2.Text = "Thông tin bản ghi";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(238, 242, 247);
            pnlSearch.Controls.Add(tlpSearch);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(18, 86);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(0, 10, 0, 10);
            pnlSearch.Size = new Size(1079, 56);
            pnlSearch.TabIndex = 1;
            // 
            // tlpSearch
            // 
            tlpSearch.ColumnCount = 3;
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlpSearch.Controls.Add(txtTimkiem, 0, 0);
            tlpSearch.Controls.Add(btnTimkiem, 1, 0);
            tlpSearch.Controls.Add(btnLoadtable, 2, 0);
            tlpSearch.Dock = DockStyle.Fill;
            tlpSearch.Location = new Point(0, 10);
            tlpSearch.Name = "tlpSearch";
            tlpSearch.RowCount = 1;
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearch.Size = new Size(1079, 36);
            tlpSearch.TabIndex = 0;
            // 
            // txtTimkiem
            // 
            txtTimkiem.BackColor = Color.White;
            txtTimkiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimkiem.Dock = DockStyle.Fill;
            txtTimkiem.Font = new Font("Segoe UI", 11F);
            txtTimkiem.Location = new Point(0, 2);
            txtTimkiem.Margin = new Padding(0, 2, 12, 2);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.PlaceholderText = "🔍  Nhập từ khóa tìm kiếm theo tên, loại hoặc phòng...";
            txtTimkiem.Size = new Size(827, 32);
            txtTimkiem.TabIndex = 1;
            txtTimkiem.TextChanged += txtTimkiem_TextChanged;
            // 
            // btnTimkiem
            // 
            btnTimkiem.BackColor = Color.FromArgb(37, 117, 212);
            btnTimkiem.Cursor = Cursors.Hand;
            btnTimkiem.Dock = DockStyle.Fill;
            btnTimkiem.FlatAppearance.BorderSize = 0;
            btnTimkiem.FlatStyle = FlatStyle.Flat;
            btnTimkiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTimkiem.ForeColor = Color.White;
            btnTimkiem.Location = new Point(839, 1);
            btnTimkiem.Margin = new Padding(0, 1, 10, 1);
            btnTimkiem.Name = "btnTimkiem";
            btnTimkiem.Size = new Size(115, 34);
            btnTimkiem.TabIndex = 2;
            btnTimkiem.Text = "Tìm kiếm";
            btnTimkiem.UseVisualStyleBackColor = false;
            btnTimkiem.Click += btnTimkiem_Click;
            // 
            // btnLoadtable
            // 
            btnLoadtable.BackColor = Color.FromArgb(108, 122, 137);
            btnLoadtable.Cursor = Cursors.Hand;
            btnLoadtable.Dock = DockStyle.Fill;
            btnLoadtable.FlatAppearance.BorderSize = 0;
            btnLoadtable.FlatStyle = FlatStyle.Flat;
            btnLoadtable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLoadtable.ForeColor = Color.White;
            btnLoadtable.Location = new Point(964, 1);
            btnLoadtable.Margin = new Padding(0, 1, 0, 1);
            btnLoadtable.Name = "btnLoadtable";
            btnLoadtable.Size = new Size(115, 34);
            btnLoadtable.TabIndex = 3;
            btnLoadtable.Text = "Tải lại";
            btnLoadtable.UseVisualStyleBackColor = false;
            btnLoadtable.Click += btnLoadtable_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(20, 38, 60);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label12);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(18, 14);
            panel1.Name = "panel1";
            panel1.Size = new Size(1079, 72);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1079, 72);
            label1.TabIndex = 0;
            label1.Text = "HỆ THỐNG QUẢN LÝ CƠ SỞ VẬT CHẤT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label12
            // 
            label12.Location = new Point(0, 0);
            label12.Name = "label12";
            label12.Size = new Size(100, 23);
            label12.TabIndex = 1;
            label12.Text = "Theo dõi phòng học, thiết bị và tình trạng sử dụng";
            label12.Visible = false;
            // 
            // label10
            // 
            label10.Location = new Point(0, 0);
            label10.Name = "label10";
            label10.Size = new Size(100, 23);
            label10.TabIndex = 0;
            // 
            // label11
            // 
            label11.Location = new Point(0, 0);
            label11.Name = "label11";
            label11.Size = new Size(100, 23);
            label11.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1360, 820);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cơ sở vật chất";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlSidebarTop.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCosovatchat).EndInit();
            panel3.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            flpDetailButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            tlpSearch.ResumeLayout(false);
            tlpSearch.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlSidebarTop;
        private Label lblBrand;
        private FlowLayoutPanel flpMenu;
        private Panel pnlSidebarBottom;
        private Button btnDanhSach;

        private Panel pnlMain;
        private Panel pnlSearch;
        private TableLayoutPanel tlpSearch;
        private TableLayoutPanel tlpInputs;
        private FlowLayoutPanel flpDetailButtons;

        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtPhong;
        private TextBox txtNgaynhap;
        private TextBox txtSoluong;
        private TextBox txtTen;
        private ComboBox cboTinhtrang;
        private ComboBox cboLoai;
        private Button btnCapnhat;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnThoat;
        private Button btnLamtrong;
        private Button btnThem;
        private TextBox txtGhichu;
        private DataGridView dgvCosovatchat;
        private Label label10;
        private Label label12;
        private Label label11;
        private TextBox txtTimkiem;
        private Button btnTimkiem;
        private Button btnLoadtable;
        private Button btnThemloai;
        private Label label13;
        private TextBox txtMa;
        private ContextMenuStrip contextMenuStrip1;
        private Button btnnewuser;
        private Button btnPheDuyetMK;
        private NotifyIcon notifyIcon1;
        private NotifyIcon notifyIcon2;
        private NotifyIcon notifyIcon3;
        private ImageList imageList1;
        private SqlDataAdapter sqlDataAdapter1;
        private Button btnNhapexcel;
        private Button btnDongmain;
        private DataGridViewTextBoxColumn colma;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colLoai;
        private DataGridViewTextBoxColumn colPhong;
        private DataGridViewTextBoxColumn ColSoluong;
        private DataGridViewTextBoxColumn colTinhtrang;
        private DataGridViewTextBoxColumn ColNgaynhap;
        private DataGridViewTextBoxColumn ColGhichu;
        private Label lblBrandIcon;
        private Button btnXuatExcel;
        private Button btnTrangThai;
    }
}