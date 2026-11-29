using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    partial class FrmPheDuyetMatKhau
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
            btnDuyet = new Button();
            btnTuChoi = new Button();
            btnTaiLai = new Button();
            pnlSidebarBottom = new Panel();
            btnDong = new Button();
            pnlSidebarTop = new Panel();
            lblBrand = new Label();
            pnlMain = new Panel();
            panelGrid = new Panel();
            dgvYeuCau = new DataGridView();
            colMaYC = new DataGridViewTextBoxColumn();
            colMaTK = new DataGridViewTextBoxColumn();
            colTenDN = new DataGridViewTextBoxColumn();
            colGmail = new DataGridViewTextBoxColumn();
            colNgayYC = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            panelDetail = new Panel();
            tlpInputs = new TableLayoutPanel();
            lblTenDN = new Label();
            txtTenDN = new TextBox();
            lblGmail = new Label();
            txtGmail = new TextBox();
            lblMatKhauMoi = new Label();
            txtMatKhauMoi = new TextBox();
            btnTaoMK = new Button();
            lblGhiChuMK = new Label();
            lblDetail = new Label();
            panelBanner = new Panel();
            lblBanner = new Label();
            pnlSidebar.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlSidebarTop.SuspendLayout();
            pnlMain.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvYeuCau).BeginInit();
            panelDetail.SuspendLayout();
            tlpInputs.SuspendLayout();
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
            pnlSidebar.Size = new Size(245, 680);
            pnlSidebar.TabIndex = 1;
            // 
            // flpMenu
            // 
            flpMenu.Controls.Add(btnDuyet);
            flpMenu.Controls.Add(btnTuChoi);
            flpMenu.Controls.Add(btnTaiLai);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 84);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(14, 10, 14, 10);
            flpMenu.Size = new Size(245, 524);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.FromArgb(22, 163, 74);
            btnDuyet.Cursor = Cursors.Hand;
            btnDuyet.FlatAppearance.BorderSize = 0;
            btnDuyet.FlatStyle = FlatStyle.Flat;
            btnDuyet.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(14, 10);
            btnDuyet.Margin = new Padding(0, 0, 0, 10);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Padding = new Padding(14, 0, 0, 0);
            btnDuyet.Size = new Size(215, 46);
            btnDuyet.TabIndex = 0;
            btnDuyet.Text = "✔   Duyệt & Cấp MK";
            btnDuyet.TextAlign = ContentAlignment.MiddleLeft;
            btnDuyet.UseVisualStyleBackColor = false;
            btnDuyet.Click += btnDuyet_Click;
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.FromArgb(20, 38, 60);
            btnTuChoi.Cursor = Cursors.Hand;
            btnTuChoi.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnTuChoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnTuChoi.FlatStyle = FlatStyle.Flat;
            btnTuChoi.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTuChoi.ForeColor = Color.White;
            btnTuChoi.Location = new Point(14, 66);
            btnTuChoi.Margin = new Padding(0, 0, 0, 10);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Padding = new Padding(14, 0, 0, 0);
            btnTuChoi.Size = new Size(215, 46);
            btnTuChoi.TabIndex = 1;
            btnTuChoi.Text = "✖   Từ chối yêu cầu";
            btnTuChoi.TextAlign = ContentAlignment.MiddleLeft;
            btnTuChoi.UseVisualStyleBackColor = false;
            btnTuChoi.Click += btnTuChoi_Click;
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
            btnTaiLai.Location = new Point(14, 122);
            btnTaiLai.Margin = new Padding(0, 0, 0, 10);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Padding = new Padding(14, 0, 0, 0);
            btnTaiLai.Size = new Size(215, 46);
            btnTaiLai.TabIndex = 2;
            btnTaiLai.Text = "🔄   Tải lại danh sách";
            btnTaiLai.TextAlign = ContentAlignment.MiddleLeft;
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // pnlSidebarBottom
            // 
            pnlSidebarBottom.Controls.Add(btnDong);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Location = new Point(0, 608);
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
            lblBrand.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(12, 20);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(221, 54);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "PHÊ DUYỆT MK";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panelGrid);
            pnlMain.Controls.Add(panelDetail);
            pnlMain.Controls.Add(panelBanner);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(245, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(955, 680);
            pnlMain.TabIndex = 0;
            // 
            // panelGrid
            // 
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(dgvYeuCau);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(18, 86);
            panelGrid.Name = "panelGrid";
            panelGrid.Padding = new Padding(0, 10, 0, 0);
            panelGrid.Size = new Size(919, 385);
            panelGrid.TabIndex = 0;
            // 
            // dgvYeuCau
            // 
            dgvYeuCau.AllowUserToAddRows = false;
            dgvYeuCau.AllowUserToDeleteRows = false;
            dgvYeuCau.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvYeuCau.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvYeuCau.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvYeuCau.BackgroundColor = Color.White;
            dgvYeuCau.BorderStyle = BorderStyle.None;
            dgvYeuCau.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dgvYeuCau.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvYeuCau.ColumnHeadersHeight = 38;
            dgvYeuCau.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvYeuCau.Columns.AddRange(new DataGridViewColumn[] { colMaYC, colMaTK, colTenDN, colGmail, colNgayYC, colTrangThai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvYeuCau.DefaultCellStyle = dataGridViewCellStyle3;
            dgvYeuCau.Dock = DockStyle.Fill;
            dgvYeuCau.EnableHeadersVisualStyles = false;
            dgvYeuCau.GridColor = Color.FromArgb(226, 232, 240);
            dgvYeuCau.Location = new Point(0, 10);
            dgvYeuCau.MultiSelect = false;
            dgvYeuCau.Name = "dgvYeuCau";
            dgvYeuCau.ReadOnly = true;
            dgvYeuCau.RowHeadersVisible = false;
            dgvYeuCau.RowHeadersWidth = 51;
            dgvYeuCau.RowTemplate.Height = 34;
            dgvYeuCau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvYeuCau.Size = new Size(917, 373);
            dgvYeuCau.TabIndex = 0;
            dgvYeuCau.CellClick += dgvYeuCau_CellClick;
            // 
            // colMaYC
            // 
            colMaYC.DataPropertyName = "MaYeuCau";
            colMaYC.FillWeight = 55F;
            colMaYC.HeaderText = "Mã YC";
            colMaYC.MinimumWidth = 6;
            colMaYC.Name = "colMaYC";
            colMaYC.ReadOnly = true;
            // 
            // colMaTK
            // 
            colMaTK.DataPropertyName = "MaTaiKhoan";
            colMaTK.FillWeight = 75F;
            colMaTK.HeaderText = "Mã TK";
            colMaTK.MinimumWidth = 6;
            colMaTK.Name = "colMaTK";
            colMaTK.ReadOnly = true;
            // 
            // colTenDN
            // 
            colTenDN.DataPropertyName = "TenDangNhap";
            colTenDN.FillWeight = 105F;
            colTenDN.HeaderText = "Tên đăng nhập";
            colTenDN.MinimumWidth = 6;
            colTenDN.Name = "colTenDN";
            colTenDN.ReadOnly = true;
            // 
            // colGmail
            // 
            colGmail.DataPropertyName = "Gmail";
            colGmail.FillWeight = 140F;
            colGmail.HeaderText = "Gmail xác nhận";
            colGmail.MinimumWidth = 6;
            colGmail.Name = "colGmail";
            colGmail.ReadOnly = true;
            // 
            // colNgayYC
            // 
            colNgayYC.DataPropertyName = "NgayYeuCau";
            colNgayYC.FillWeight = 105F;
            colNgayYC.HeaderText = "Thời gian gửi";
            colNgayYC.MinimumWidth = 6;
            colNgayYC.Name = "colNgayYC";
            colNgayYC.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.FillWeight = 85F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // panelDetail
            // 
            panelDetail.BackColor = Color.FromArgb(228, 234, 242);
            panelDetail.BorderStyle = BorderStyle.FixedSingle;
            panelDetail.Controls.Add(tlpInputs);
            panelDetail.Controls.Add(lblDetail);
            panelDetail.Dock = DockStyle.Bottom;
            panelDetail.Location = new Point(18, 471);
            panelDetail.Name = "panelDetail";
            panelDetail.Padding = new Padding(18, 10, 18, 12);
            panelDetail.Size = new Size(919, 195);
            panelDetail.TabIndex = 1;
            // 
            // tlpInputs
            // 
            tlpInputs.ColumnCount = 4;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpInputs.Controls.Add(lblTenDN, 0, 0);
            tlpInputs.Controls.Add(txtTenDN, 1, 0);
            tlpInputs.Controls.Add(lblGmail, 0, 1);
            tlpInputs.Controls.Add(txtGmail, 1, 1);
            tlpInputs.Controls.Add(lblMatKhauMoi, 2, 0);
            tlpInputs.Controls.Add(txtMatKhauMoi, 3, 0);
            tlpInputs.Controls.Add(btnTaoMK, 3, 1);
            tlpInputs.Controls.Add(lblGhiChuMK, 0, 2);
            tlpInputs.Dock = DockStyle.Fill;
            tlpInputs.Location = new Point(18, 42);
            tlpInputs.Name = "tlpInputs";
            tlpInputs.RowCount = 3;
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            tlpInputs.Size = new Size(881, 139);
            tlpInputs.TabIndex = 0;
            // 
            // lblTenDN
            // 
            lblTenDN.Anchor = AnchorStyles.Left;
            lblTenDN.AutoSize = true;
            lblTenDN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTenDN.Location = new Point(3, 0);
            lblTenDN.Name = "lblTenDN";
            lblTenDN.Size = new Size(88, 46);
            lblTenDN.TabIndex = 0;
            lblTenDN.Text = "Tên đăng nhập";
            // 
            // txtTenDN
            // 
            txtTenDN.BackColor = Color.FromArgb(241, 245, 249);
            txtTenDN.Dock = DockStyle.Fill;
            txtTenDN.Font = new Font("Segoe UI", 10F);
            txtTenDN.Location = new Point(133, 6);
            txtTenDN.Margin = new Padding(3, 6, 20, 6);
            txtTenDN.Name = "txtTenDN";
            txtTenDN.ReadOnly = true;
            txtTenDN.Size = new Size(256, 30);
            txtTenDN.TabIndex = 1;
            // 
            // lblGmail
            // 
            lblGmail.Anchor = AnchorStyles.Left;
            lblGmail.AutoSize = true;
            lblGmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGmail.Location = new Point(3, 59);
            lblGmail.Name = "lblGmail";
            lblGmail.Size = new Size(97, 23);
            lblGmail.TabIndex = 2;
            lblGmail.Text = "Gmail User";
            // 
            // txtGmail
            // 
            txtGmail.BackColor = Color.FromArgb(241, 245, 249);
            txtGmail.Dock = DockStyle.Fill;
            txtGmail.Font = new Font("Segoe UI", 10F);
            txtGmail.Location = new Point(133, 53);
            txtGmail.Margin = new Padding(3, 6, 20, 6);
            txtGmail.Name = "txtGmail";
            txtGmail.ReadOnly = true;
            txtGmail.Size = new Size(256, 30);
            txtGmail.TabIndex = 3;
            // 
            // lblMatKhauMoi
            // 
            lblMatKhauMoi.Anchor = AnchorStyles.Left;
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMatKhauMoi.Location = new Point(412, 12);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Size = new Size(123, 23);
            lblMatKhauMoi.TabIndex = 4;
            lblMatKhauMoi.Text = "Mật khẩu mới";
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Dock = DockStyle.Fill;
            txtMatKhauMoi.Font = new Font("Segoe UI", 10F);
            txtMatKhauMoi.Location = new Point(542, 6);
            txtMatKhauMoi.Margin = new Padding(3, 6, 3, 6);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.PlaceholderText = "Nhập mật khẩu mới cho User...";
            txtMatKhauMoi.Size = new Size(336, 30);
            txtMatKhauMoi.TabIndex = 5;
            // 
            // btnTaoMK
            // 
            btnTaoMK.BackColor = Color.FromArgb(37, 117, 212);
            btnTaoMK.Cursor = Cursors.Hand;
            btnTaoMK.FlatAppearance.BorderSize = 0;
            btnTaoMK.FlatStyle = FlatStyle.Flat;
            btnTaoMK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTaoMK.ForeColor = Color.White;
            btnTaoMK.Location = new Point(542, 52);
            btnTaoMK.Margin = new Padding(3, 5, 3, 5);
            btnTaoMK.Name = "btnTaoMK";
            btnTaoMK.Size = new Size(185, 34);
            btnTaoMK.TabIndex = 6;
            btnTaoMK.Text = "🎲 Tạo MK ngẫu nhiên";
            btnTaoMK.UseVisualStyleBackColor = false;
            btnTaoMK.Click += btnTaoMK_Click;
            // 
            // lblGhiChuMK
            // 
            lblGhiChuMK.Anchor = AnchorStyles.Left;
            lblGhiChuMK.AutoSize = true;
            tlpInputs.SetColumnSpan(lblGhiChuMK, 4);
            lblGhiChuMK.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblGhiChuMK.ForeColor = Color.FromArgb(71, 85, 105);
            lblGhiChuMK.Location = new Point(3, 106);
            lblGhiChuMK.Name = "lblGhiChuMK";
            lblGhiChuMK.Size = new Size(470, 20);
            lblGhiChuMK.TabIndex = 7;
            lblGhiChuMK.Text = "• Mật khẩu mới: tối thiểu 8 ký tự, gồm chữ hoa, chữ số và ký tự đặc biệt.";
            // 
            // lblDetail
            // 
            lblDetail.Dock = DockStyle.Top;
            lblDetail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetail.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetail.Location = new Point(18, 10);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(881, 32);
            lblDetail.TabIndex = 1;
            lblDetail.Text = "Cấp lại mật khẩu cho yêu cầu đang chọn";
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(20, 38, 60);
            panelBanner.Controls.Add(lblBanner);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(18, 14);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(919, 72);
            panelBanner.TabIndex = 2;
            // 
            // lblBanner
            // 
            lblBanner.Dock = DockStyle.Fill;
            lblBanner.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBanner.ForeColor = Color.White;
            lblBanner.Location = new Point(0, 0);
            lblBanner.Name = "lblBanner";
            lblBanner.Size = new Size(919, 72);
            lblBanner.TabIndex = 0;
            lblBanner.Text = "QUẢN LÝ PHÊ DUYỆT QUÊN MẬT KHẨU";
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmPheDuyetMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 680);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(980, 580);
            Name = "FrmPheDuyetMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phê duyệt yêu cầu quên mật khẩu";
            pnlSidebar.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlSidebarTop.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvYeuCau).EndInit();
            panelDetail.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            panelBanner.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar, pnlSidebarTop, pnlSidebarBottom, pnlMain, panelBanner, panelGrid, panelDetail;
        private FlowLayoutPanel flpMenu;
        private TableLayoutPanel tlpInputs;
        private Label lblBrand, lblBanner, lblDetail, lblTenDN, lblGmail, lblMatKhauMoi, lblGhiChuMK;
        private Button btnDuyet, btnTuChoi, btnTaiLai, btnDong, btnTaoMK;
        private TextBox txtTenDN, txtGmail, txtMatKhauMoi;
        private DataGridView dgvYeuCau;
        private DataGridViewTextBoxColumn colMaYC, colMaTK, colTenDN, colGmail, colNgayYC, colTrangThai;
    }
}