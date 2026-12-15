using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    partial class FrmTrangthai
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            flpMenu = new FlowLayoutPanel();
            btnBaoCaoMoi = new Button();
            btnGuiBaoCao = new Button();
            btnHuyBaoCao = new Button();
            btnCapNhatTrangThai = new Button();
            btnTaiLai = new Button();
            pnlSidebarBottom = new Panel();
            btnDong = new Button();
            pnlSidebarTop = new Panel();
            lblBrand = new Label();
            pnlMain = new Panel();
            panelGrid = new Panel();
            dgvTrangThai = new DataGridView();
            colMaCSVC = new DataGridViewTextBoxColumn();
            colTenCSVC = new DataGridViewTextBoxColumn();
            colLoai = new DataGridViewTextBoxColumn();
            colPhong = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            colSoLuongHong = new DataGridViewTextBoxColumn();
            colMoTa = new DataGridViewTextBoxColumn();
            colNguoiBao = new DataGridViewTextBoxColumn();
            colGhiChuAdmin = new DataGridViewTextBoxColumn();
            panelDetail = new Panel();
            tlpInputs = new TableLayoutPanel();
            lblCSVC = new Label();
            pnlThietBi = new Panel();
            cboChonCSVC = new ComboBox();
            txtCSVC = new TextBox();
            lblSoLuongHong = new Label();
            nudSoLuongHong = new NumericUpDown();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            lblTrangThaiMoi = new Label();
            cboTrangThaiMoi = new ComboBox();
            lblGhiChuAdmin = new Label();
            txtGhiChuAdmin = new TextBox();
            lblDetail = new Label();
            pnlFilter = new Panel();
            lblHuongDan = new Label();
            cboLocTrangThai = new ComboBox();
            lblLoc = new Label();
            panelBanner = new Panel();
            lblBanner = new Label();
            pnlSidebar.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlSidebarTop.SuspendLayout();
            pnlMain.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrangThai).BeginInit();
            panelDetail.SuspendLayout();
            tlpInputs.SuspendLayout();
            pnlThietBi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongHong).BeginInit();
            pnlFilter.SuspendLayout();
            panelBanner.SuspendLayout();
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
            pnlSidebar.Size = new Size(245, 720);
            pnlSidebar.TabIndex = 1;
            // 
            // flpMenu
            // 
            flpMenu.Controls.Add(btnBaoCaoMoi);
            flpMenu.Controls.Add(btnGuiBaoCao);
            flpMenu.Controls.Add(btnHuyBaoCao);
            flpMenu.Controls.Add(btnCapNhatTrangThai);
            flpMenu.Controls.Add(btnTaiLai);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 84);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(14, 10, 14, 10);
            flpMenu.Size = new Size(245, 564);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            // 
            // btnBaoCaoMoi
            // 
            btnBaoCaoMoi.BackColor = Color.FromArgb(37, 99, 235);
            btnBaoCaoMoi.Cursor = Cursors.Hand;
            btnBaoCaoMoi.FlatAppearance.BorderSize = 0;
            btnBaoCaoMoi.FlatStyle = FlatStyle.Flat;
            btnBaoCaoMoi.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBaoCaoMoi.ForeColor = Color.White;
            btnBaoCaoMoi.Location = new Point(14, 10);
            btnBaoCaoMoi.Margin = new Padding(0, 0, 0, 10);
            btnBaoCaoMoi.Name = "btnBaoCaoMoi";
            btnBaoCaoMoi.Padding = new Padding(14, 0, 0, 0);
            btnBaoCaoMoi.Size = new Size(215, 46);
            btnBaoCaoMoi.TabIndex = 0;
            btnBaoCaoMoi.Text = "➕   Báo cáo mới";
            btnBaoCaoMoi.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoCaoMoi.UseVisualStyleBackColor = false;
            btnBaoCaoMoi.Click += btnBaoCaoMoi_Click;
            // 
            // btnGuiBaoCao
            // 
            btnGuiBaoCao.BackColor = Color.FromArgb(217, 119, 6);
            btnGuiBaoCao.Cursor = Cursors.Hand;
            btnGuiBaoCao.FlatAppearance.BorderSize = 0;
            btnGuiBaoCao.FlatStyle = FlatStyle.Flat;
            btnGuiBaoCao.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGuiBaoCao.ForeColor = Color.White;
            btnGuiBaoCao.Location = new Point(14, 66);
            btnGuiBaoCao.Margin = new Padding(0, 0, 0, 10);
            btnGuiBaoCao.Name = "btnGuiBaoCao";
            btnGuiBaoCao.Padding = new Padding(14, 0, 0, 0);
            btnGuiBaoCao.Size = new Size(215, 46);
            btnGuiBaoCao.TabIndex = 1;
            btnGuiBaoCao.Text = "📢   Gửi báo cáo hỏng";
            btnGuiBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnGuiBaoCao.UseVisualStyleBackColor = false;
            btnGuiBaoCao.Click += btnGuiBaoCao_Click;
            // 
            // btnHuyBaoCao
            // 
            btnHuyBaoCao.BackColor = Color.FromArgb(20, 38, 60);
            btnHuyBaoCao.Cursor = Cursors.Hand;
            btnHuyBaoCao.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnHuyBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnHuyBaoCao.FlatStyle = FlatStyle.Flat;
            btnHuyBaoCao.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnHuyBaoCao.ForeColor = Color.White;
            btnHuyBaoCao.Location = new Point(14, 122);
            btnHuyBaoCao.Margin = new Padding(0, 0, 0, 10);
            btnHuyBaoCao.Name = "btnHuyBaoCao";
            btnHuyBaoCao.Padding = new Padding(14, 0, 0, 0);
            btnHuyBaoCao.Size = new Size(215, 46);
            btnHuyBaoCao.TabIndex = 2;
            btnHuyBaoCao.Text = "🗑   Hủy báo cáo";
            btnHuyBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnHuyBaoCao.UseVisualStyleBackColor = false;
            btnHuyBaoCao.Click += btnHuyBaoCao_Click;
            // 
            // btnCapNhatTrangThai
            // 
            btnCapNhatTrangThai.BackColor = Color.FromArgb(22, 163, 74);
            btnCapNhatTrangThai.Cursor = Cursors.Hand;
            btnCapNhatTrangThai.FlatAppearance.BorderSize = 0;
            btnCapNhatTrangThai.FlatStyle = FlatStyle.Flat;
            btnCapNhatTrangThai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCapNhatTrangThai.ForeColor = Color.White;
            btnCapNhatTrangThai.Location = new Point(14, 178);
            btnCapNhatTrangThai.Margin = new Padding(0, 0, 0, 10);
            btnCapNhatTrangThai.Name = "btnCapNhatTrangThai";
            btnCapNhatTrangThai.Padding = new Padding(14, 0, 0, 0);
            btnCapNhatTrangThai.Size = new Size(215, 46);
            btnCapNhatTrangThai.TabIndex = 3;
            btnCapNhatTrangThai.Text = "💾   Cập nhật trạng thái";
            btnCapNhatTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhatTrangThai.UseVisualStyleBackColor = false;
            btnCapNhatTrangThai.Click += btnCapNhatTrangThai_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.FromArgb(20, 38, 60);
            btnTaiLai.Cursor = Cursors.Hand;
            btnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnTaiLai.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTaiLai.ForeColor = Color.White;
            btnTaiLai.Location = new Point(14, 234);
            btnTaiLai.Margin = new Padding(0, 0, 0, 10);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Padding = new Padding(14, 0, 0, 0);
            btnTaiLai.Size = new Size(215, 46);
            btnTaiLai.TabIndex = 4;
            btnTaiLai.Text = "🔄   Tải lại";
            btnTaiLai.TextAlign = ContentAlignment.MiddleLeft;
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // pnlSidebarBottom
            // 
            pnlSidebarBottom.Controls.Add(btnDong);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Location = new Point(0, 648);
            pnlSidebarBottom.Name = "pnlSidebarBottom";
            pnlSidebarBottom.Padding = new Padding(14, 10, 14, 14);
            pnlSidebarBottom.Size = new Size(245, 72);
            pnlSidebarBottom.TabIndex = 1;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(20, 38, 60);
            btnDong.Cursor = Cursors.Hand;
            btnDong.Dock = DockStyle.Fill;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnDong.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(14, 10);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(217, 48);
            btnDong.TabIndex = 0;
            btnDong.Text = "⬅   Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // pnlSidebarTop
            // 
            pnlSidebarTop.Controls.Add(lblBrand);
            pnlSidebarTop.Dock = DockStyle.Top;
            pnlSidebarTop.Location = new Point(0, 0);
            pnlSidebarTop.Name = "pnlSidebarTop";
            pnlSidebarTop.Padding = new Padding(12, 20, 12, 10);
            pnlSidebarTop.Size = new Size(245, 84);
            pnlSidebarTop.TabIndex = 2;
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(12, 20);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(221, 54);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "TRẠNG THÁI CSVC";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panelGrid);
            pnlMain.Controls.Add(panelDetail);
            pnlMain.Controls.Add(pnlFilter);
            pnlMain.Controls.Add(panelBanner);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(245, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(995, 720);
            pnlMain.TabIndex = 0;
            // 
            // panelGrid
            // 
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(dgvTrangThai);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(18, 134);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(959, 352);
            panelGrid.TabIndex = 0;
            // 
            // dgvTrangThai
            // 
            dgvTrangThai.AllowUserToAddRows = false;
            dgvTrangThai.AllowUserToDeleteRows = false;
            dgvTrangThai.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvTrangThai.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTrangThai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrangThai.BackgroundColor = Color.White;
            dgvTrangThai.BorderStyle = BorderStyle.None;
            dgvTrangThai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dgvTrangThai.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTrangThai.ColumnHeadersHeight = 38;
            dgvTrangThai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTrangThai.Columns.AddRange(new DataGridViewColumn[] { colMaCSVC, colTenCSVC, colLoai, colPhong, colTrangThai, colSoLuongHong, colMoTa, colNguoiBao, colGhiChuAdmin });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTrangThai.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTrangThai.Dock = DockStyle.Fill;
            dgvTrangThai.EnableHeadersVisualStyles = false;
            dgvTrangThai.GridColor = Color.FromArgb(226, 232, 240);
            dgvTrangThai.Location = new Point(0, 0);
            dgvTrangThai.MultiSelect = false;
            dgvTrangThai.Name = "dgvTrangThai";
            dgvTrangThai.ReadOnly = true;
            dgvTrangThai.RowHeadersVisible = false;
            dgvTrangThai.RowHeadersWidth = 51;
            dgvTrangThai.RowTemplate.Height = 34;
            dgvTrangThai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrangThai.Size = new Size(957, 350);
            dgvTrangThai.TabIndex = 0;
            dgvTrangThai.CellClick += dgvTrangThai_CellClick;
            dgvTrangThai.CellContentClick += dgvTrangThai_CellContentClick;
            // 
            // colMaCSVC
            // 
            colMaCSVC.DataPropertyName = "MaCSVC";
            colMaCSVC.FillWeight = 70F;
            colMaCSVC.HeaderText = "Mã CSVC";
            colMaCSVC.MinimumWidth = 6;
            colMaCSVC.Name = "colMaCSVC";
            colMaCSVC.ReadOnly = true;
            // 
            // colTenCSVC
            // 
            colTenCSVC.DataPropertyName = "TenCSVC";
            colTenCSVC.FillWeight = 110F;
            colTenCSVC.HeaderText = "Tên cơ sở vật chất";
            colTenCSVC.MinimumWidth = 6;
            colTenCSVC.Name = "colTenCSVC";
            colTenCSVC.ReadOnly = true;
            // 
            // colLoai
            // 
            colLoai.DataPropertyName = "TenLoai";
            colLoai.FillWeight = 85F;
            colLoai.HeaderText = "Loại";
            colLoai.MinimumWidth = 6;
            colLoai.Name = "colLoai";
            colLoai.ReadOnly = true;
            // 
            // colPhong
            // 
            colPhong.DataPropertyName = "PhongKhuVuc";
            colPhong.FillWeight = 85F;
            colPhong.HeaderText = "Phòng / Khu vực";
            colPhong.MinimumWidth = 6;
            colPhong.Name = "colPhong";
            colPhong.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TinhTrang";
            colTrangThai.FillWeight = 80F;
            colTrangThai.HeaderText = "Tình trạng";
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // colSoLuongHong
            // 
            colSoLuongHong.DataPropertyName = "SoLuongHong";
            colSoLuongHong.FillWeight = 55F;
            colSoLuongHong.HeaderText = "SL hỏng";
            colSoLuongHong.MinimumWidth = 6;
            colSoLuongHong.Name = "colSoLuongHong";
            colSoLuongHong.ReadOnly = true;
            // 
            // colMoTa
            // 
            colMoTa.DataPropertyName = "MoTaSuCo";
            colMoTa.FillWeight = 130F;
            colMoTa.HeaderText = "Mô tả sự cố / Ghi chú";
            colMoTa.MinimumWidth = 6;
            colMoTa.Name = "colMoTa";
            colMoTa.ReadOnly = true;
            // 
            // colNguoiBao
            // 
            colNguoiBao.DataPropertyName = "NguoiBaoCao";
            colNguoiBao.FillWeight = 70F;
            colNguoiBao.HeaderText = "Người báo";
            colNguoiBao.MinimumWidth = 6;
            colNguoiBao.Name = "colNguoiBao";
            colNguoiBao.ReadOnly = true;
            // 
            // colGhiChuAdmin
            // 
            colGhiChuAdmin.DataPropertyName = "GhiChuAdmin";
            colGhiChuAdmin.FillWeight = 110F;
            colGhiChuAdmin.HeaderText = "Phản hồi Admin";
            colGhiChuAdmin.MinimumWidth = 6;
            colGhiChuAdmin.Name = "colGhiChuAdmin";
            colGhiChuAdmin.ReadOnly = true;
            // 
            // panelDetail
            // 
            panelDetail.BackColor = Color.FromArgb(228, 234, 242);
            panelDetail.BorderStyle = BorderStyle.FixedSingle;
            panelDetail.Controls.Add(tlpInputs);
            panelDetail.Controls.Add(lblDetail);
            panelDetail.Dock = DockStyle.Bottom;
            panelDetail.Location = new Point(18, 486);
            panelDetail.Name = "panelDetail";
            panelDetail.Padding = new Padding(18, 10, 18, 12);
            panelDetail.Size = new Size(959, 220);
            panelDetail.TabIndex = 1;
            // 
            // tlpInputs
            // 
            tlpInputs.ColumnCount = 4;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpInputs.Controls.Add(lblCSVC, 0, 0);
            tlpInputs.Controls.Add(pnlThietBi, 1, 0);
            tlpInputs.Controls.Add(lblSoLuongHong, 2, 0);
            tlpInputs.Controls.Add(nudSoLuongHong, 3, 0);
            tlpInputs.Controls.Add(lblMoTa, 0, 1);
            tlpInputs.Controls.Add(txtMoTa, 1, 1);
            tlpInputs.Controls.Add(lblTrangThaiMoi, 2, 1);
            tlpInputs.Controls.Add(cboTrangThaiMoi, 3, 1);
            tlpInputs.Controls.Add(lblGhiChuAdmin, 0, 2);
            tlpInputs.Controls.Add(txtGhiChuAdmin, 1, 2);
            tlpInputs.Dock = DockStyle.Fill;
            tlpInputs.Location = new Point(18, 42);
            tlpInputs.Name = "tlpInputs";
            tlpInputs.RowCount = 3;
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpInputs.Size = new Size(921, 164);
            tlpInputs.TabIndex = 0;
            // 
            // lblCSVC
            // 
            lblCSVC.Anchor = AnchorStyles.Left;
            lblCSVC.AutoSize = true;
            lblCSVC.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCSVC.Location = new Point(3, 15);
            lblCSVC.Name = "lblCSVC";
            lblCSVC.Size = new Size(72, 23);
            lblCSVC.TabIndex = 0;
            lblCSVC.Text = "Thiết bị";
            // 
            // pnlThietBi
            // 
            pnlThietBi.BackColor = Color.Transparent;
            pnlThietBi.Controls.Add(cboChonCSVC);
            pnlThietBi.Controls.Add(txtCSVC);
            pnlThietBi.Dock = DockStyle.Fill;
            pnlThietBi.Location = new Point(148, 6);
            pnlThietBi.Margin = new Padding(3, 6, 20, 6);
            pnlThietBi.Name = "pnlThietBi";
            pnlThietBi.Size = new Size(324, 42);
            pnlThietBi.TabIndex = 1;
            // 
            // cboChonCSVC
            // 
            cboChonCSVC.Dock = DockStyle.Fill;
            cboChonCSVC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChonCSVC.Font = new Font("Segoe UI", 10F);
            cboChonCSVC.Location = new Point(0, 0);
            cboChonCSVC.Name = "cboChonCSVC";
            cboChonCSVC.Size = new Size(324, 31);
            cboChonCSVC.TabIndex = 0;
            cboChonCSVC.Visible = false;
            cboChonCSVC.SelectedIndexChanged += cboChonCSVC_SelectedIndexChanged;
            // 
            // txtCSVC
            // 
            txtCSVC.BackColor = Color.FromArgb(248, 250, 252);
            txtCSVC.Dock = DockStyle.Fill;
            txtCSVC.Font = new Font("Segoe UI", 10F);
            txtCSVC.Location = new Point(0, 0);
            txtCSVC.Name = "txtCSVC";
            txtCSVC.PlaceholderText = "Bấm chọn thiết bị trên bảng...";
            txtCSVC.ReadOnly = true;
            txtCSVC.Size = new Size(324, 30);
            txtCSVC.TabIndex = 1;
            // 
            // lblSoLuongHong
            // 
            lblSoLuongHong.Anchor = AnchorStyles.Left;
            lblSoLuongHong.AutoSize = true;
            lblSoLuongHong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoLuongHong.Location = new Point(495, 15);
            lblSoLuongHong.Name = "lblSoLuongHong";
            lblSoLuongHong.Size = new Size(129, 23);
            lblSoLuongHong.TabIndex = 2;
            lblSoLuongHong.Text = "Số lượng hỏng";
            // 
            // nudSoLuongHong
            // 
            nudSoLuongHong.Dock = DockStyle.Fill;
            nudSoLuongHong.Font = new Font("Segoe UI", 10F);
            nudSoLuongHong.Location = new Point(640, 6);
            nudSoLuongHong.Margin = new Padding(3, 6, 3, 6);
            nudSoLuongHong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudSoLuongHong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuongHong.Name = "nudSoLuongHong";
            nudSoLuongHong.Size = new Size(278, 30);
            nudSoLuongHong.TabIndex = 3;
            nudSoLuongHong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMoTa
            // 
            lblMoTa.Anchor = AnchorStyles.Left;
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMoTa.Location = new Point(3, 69);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(103, 23);
            lblMoTa.TabIndex = 4;
            lblMoTa.Text = "Mô tả sự cố";
            // 
            // txtMoTa
            // 
            txtMoTa.Dock = DockStyle.Fill;
            txtMoTa.Font = new Font("Segoe UI", 10F);
            txtMoTa.Location = new Point(148, 60);
            txtMoTa.Margin = new Padding(3, 6, 20, 6);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.PlaceholderText = "Nhập chi tiết tình trạng hư hỏng...";
            txtMoTa.Size = new Size(324, 30);
            txtMoTa.TabIndex = 5;
            // 
            // lblTrangThaiMoi
            // 
            lblTrangThaiMoi.Anchor = AnchorStyles.Left;
            lblTrangThaiMoi.AutoSize = true;
            lblTrangThaiMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTrangThaiMoi.Location = new Point(495, 69);
            lblTrangThaiMoi.Name = "lblTrangThaiMoi";
            lblTrangThaiMoi.Size = new Size(129, 23);
            lblTrangThaiMoi.TabIndex = 6;
            lblTrangThaiMoi.Text = "Trạng thái mới";
            // 
            // cboTrangThaiMoi
            // 
            cboTrangThaiMoi.Dock = DockStyle.Fill;
            cboTrangThaiMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiMoi.Font = new Font("Segoe UI", 10F);
            cboTrangThaiMoi.Items.AddRange(new object[] { "Đang sửa chữa", "Đang sử dụng", "Cần sửa chữa", "Hỏng", "Thanh lý" });
            cboTrangThaiMoi.Location = new Point(640, 60);
            cboTrangThaiMoi.Margin = new Padding(3, 6, 3, 6);
            cboTrangThaiMoi.Name = "cboTrangThaiMoi";
            cboTrangThaiMoi.Size = new Size(278, 31);
            cboTrangThaiMoi.TabIndex = 7;
            // 
            // lblGhiChuAdmin
            // 
            lblGhiChuAdmin.Anchor = AnchorStyles.Left;
            lblGhiChuAdmin.AutoSize = true;
            lblGhiChuAdmin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGhiChuAdmin.Location = new Point(3, 124);
            lblGhiChuAdmin.Name = "lblGhiChuAdmin";
            lblGhiChuAdmin.Size = new Size(138, 23);
            lblGhiChuAdmin.TabIndex = 8;
            lblGhiChuAdmin.Text = "Phản hồi Admin";
            // 
            // txtGhiChuAdmin
            // 
            tlpInputs.SetColumnSpan(txtGhiChuAdmin, 3);
            txtGhiChuAdmin.Dock = DockStyle.Fill;
            txtGhiChuAdmin.Font = new Font("Segoe UI", 10F);
            txtGhiChuAdmin.Location = new Point(148, 114);
            txtGhiChuAdmin.Margin = new Padding(3, 6, 3, 6);
            txtGhiChuAdmin.Name = "txtGhiChuAdmin";
            txtGhiChuAdmin.PlaceholderText = "Admin nhập ghi chú xử lý / hẹn lịch sửa...";
            txtGhiChuAdmin.Size = new Size(770, 30);
            txtGhiChuAdmin.TabIndex = 9;
            // 
            // lblDetail
            // 
            lblDetail.Dock = DockStyle.Top;
            lblDetail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetail.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetail.Location = new Point(18, 10);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(921, 32);
            lblDetail.TabIndex = 1;
            lblDetail.Text = "Thông tin chi tiết";
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.FromArgb(238, 242, 247);
            pnlFilter.Controls.Add(lblHuongDan);
            pnlFilter.Controls.Add(cboLocTrangThai);
            pnlFilter.Controls.Add(lblLoc);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(18, 86);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(959, 48);
            pnlFilter.TabIndex = 2;
            // 
            // lblHuongDan
            // 
            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblHuongDan.ForeColor = Color.FromArgb(71, 85, 105);
            lblHuongDan.Location = new Point(335, 15);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(392, 21);
            lblHuongDan.TabIndex = 0;
            lblHuongDan.Text = "Chọn dòng trên bảng để xem hoặc cập nhật trạng thái.";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 10F);
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang sử dụng", "Hỏng", "Cần sửa chữa", "Đang sửa chữa", "Thanh lý" });
            cboLocTrangThai.Location = new Point(125, 10);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(190, 31);
            cboLocTrangThai.TabIndex = 1;
            cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;
            // 
            // lblLoc
            // 
            lblLoc.AutoSize = true;
            lblLoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLoc.ForeColor = Color.FromArgb(30, 41, 59);
            lblLoc.Location = new Point(4, 14);
            lblLoc.Name = "lblLoc";
            lblLoc.Size = new Size(127, 23);
            lblLoc.TabIndex = 2;
            lblLoc.Text = "Lọc trạng thái:";
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(20, 38, 60);
            panelBanner.Controls.Add(lblBanner);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(18, 14);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(959, 72);
            panelBanner.TabIndex = 3;
            // 
            // lblBanner
            // 
            lblBanner.Dock = DockStyle.Fill;
            lblBanner.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBanner.ForeColor = Color.White;
            lblBanner.Location = new Point(0, 0);
            lblBanner.Name = "lblBanner";
            lblBanner.Size = new Size(959, 72);
            lblBanner.TabIndex = 0;
            lblBanner.Text = "QUẢN LÝ TRẠNG THÁI & BÁO HỎNG CƠ SỞ VẬT CHẤT";
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmTrangthai
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 720);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1020, 600);
            Name = "FrmTrangthai";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý trạng thái & Báo hỏng cơ sở vật chất";
            pnlSidebar.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlSidebarTop.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrangThai).EndInit();
            panelDetail.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            pnlThietBi.ResumeLayout(false);
            pnlThietBi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongHong).EndInit();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            panelBanner.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar, pnlSidebarTop, pnlSidebarBottom, pnlMain, panelBanner, pnlFilter, panelGrid, panelDetail, pnlThietBi;
        private FlowLayoutPanel flpMenu;
        private TableLayoutPanel tlpInputs;
        private Label lblBrand, lblBanner, lblLoc, lblHuongDan, lblDetail, lblCSVC, lblSoLuongHong, lblTrangThaiMoi, lblMoTa, lblGhiChuAdmin;
        private Button btnBaoCaoMoi, btnGuiBaoCao, btnHuyBaoCao, btnCapNhatTrangThai, btnTaiLai, btnDong;
        private ComboBox cboLocTrangThai, cboTrangThaiMoi, cboChonCSVC;
        private NumericUpDown nudSoLuongHong;
        private TextBox txtCSVC, txtMoTa, txtGhiChuAdmin;
        private DataGridView dgvTrangThai;
        private DataGridViewTextBoxColumn colMaCSVC, colTenCSVC, colLoai, colPhong, colTrangThai, colSoLuongHong, colMoTa, colNguoiBao, colGhiChuAdmin;
    }
}