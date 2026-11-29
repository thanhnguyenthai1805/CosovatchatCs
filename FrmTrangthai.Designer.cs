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
            DataGridViewCellStyle styleAlt = new DataGridViewCellStyle();
            DataGridViewCellStyle styleHeader = new DataGridViewCellStyle();
            DataGridViewCellStyle styleCell = new DataGridViewCellStyle();

            pnlSidebar = new Panel();
            pnlSidebarTop = new Panel();
            lblBrand = new Label();
            flpMenu = new FlowLayoutPanel();
            btnGuiBaoCao = new Button();
            btnHuyBaoCao = new Button();
            btnCapNhatTrangThai = new Button();
            btnTaiLai = new Button();
            pnlSidebarBottom = new Panel();
            btnDong = new Button();

            pnlMain = new Panel();
            panelBanner = new Panel();
            lblBanner = new Label();
            pnlFilter = new Panel();
            lblLoc = new Label();
            cboLocTrangThai = new ComboBox();
            lblHuongDan = new Label();

            panelGrid = new Panel();
            dgvTrangThai = new DataGridView();
            colMaCSVC = new DataGridViewTextBoxColumn();
            colTenCSVC = new DataGridViewTextBoxColumn();
            colPhong = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            colSoLuongHong = new DataGridViewTextBoxColumn();
            colMoTa = new DataGridViewTextBoxColumn();
            colNguoiBao = new DataGridViewTextBoxColumn();
            colGhiChuAdmin = new DataGridViewTextBoxColumn();

            panelDetail = new Panel();
            lblDetail = new Label();
            tlpInputs = new TableLayoutPanel();
            lblCSVC = new Label();
            cboCSVC = new ComboBox();
            lblSoLuongHong = new Label();
            nudSoLuongHong = new NumericUpDown();
            lblTrangThaiMoi = new Label();
            cboTrangThaiMoi = new ComboBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            lblGhiChuAdmin = new Label();
            txtGhiChuAdmin = new TextBox();

            pnlSidebar.SuspendLayout();
            pnlSidebarTop.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlMain.SuspendLayout();
            panelBanner.SuspendLayout();
            pnlFilter.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrangThai).BeginInit();
            panelDetail.SuspendLayout();
            tlpInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongHong).BeginInit();
            SuspendLayout();

            // 1. SIDEBAR
            pnlSidebar.BackColor = Color.FromArgb(20, 38, 60);
            pnlSidebar.Controls.Add(flpMenu);
            pnlSidebar.Controls.Add(pnlSidebarBottom);
            pnlSidebar.Controls.Add(pnlSidebarTop);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Size = new Size(245, 720);

            pnlSidebarTop.Controls.Add(lblBrand);
            pnlSidebarTop.Dock = DockStyle.Top;
            pnlSidebarTop.Padding = new Padding(12, 20, 12, 10);
            pnlSidebarTop.Size = new Size(245, 84);

            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Text = "TRẠNG THÁI CSVC";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;

            flpMenu.Controls.Add(btnGuiBaoCao);
            flpMenu.Controls.Add(btnHuyBaoCao);
            flpMenu.Controls.Add(btnCapNhatTrangThai);
            flpMenu.Controls.Add(btnTaiLai);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Padding = new Padding(14, 10, 14, 10);
            flpMenu.WrapContents = false;

            // Nút của User
            btnGuiBaoCao.BackColor = Color.FromArgb(217, 119, 6);
            btnGuiBaoCao.Cursor = Cursors.Hand;
            btnGuiBaoCao.FlatAppearance.BorderSize = 0;
            btnGuiBaoCao.FlatStyle = FlatStyle.Flat;
            btnGuiBaoCao.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGuiBaoCao.ForeColor = Color.White;
            btnGuiBaoCao.Margin = new Padding(0, 0, 0, 10);
            btnGuiBaoCao.Padding = new Padding(14, 0, 0, 0);
            btnGuiBaoCao.Size = new Size(215, 46);
            btnGuiBaoCao.Text = "📢   Gửi báo cáo hỏng";
            btnGuiBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnGuiBaoCao.UseVisualStyleBackColor = false;
            btnGuiBaoCao.Click += btnGuiBaoCao_Click;

            btnHuyBaoCao.BackColor = Color.FromArgb(20, 38, 60);
            btnHuyBaoCao.Cursor = Cursors.Hand;
            btnHuyBaoCao.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnHuyBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnHuyBaoCao.FlatStyle = FlatStyle.Flat;
            btnHuyBaoCao.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnHuyBaoCao.ForeColor = Color.White;
            btnHuyBaoCao.Margin = new Padding(0, 0, 0, 10);
            btnHuyBaoCao.Padding = new Padding(14, 0, 0, 0);
            btnHuyBaoCao.Size = new Size(215, 46);
            btnHuyBaoCao.Text = "🗑   Hủy báo cáo";
            btnHuyBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnHuyBaoCao.UseVisualStyleBackColor = false;
            btnHuyBaoCao.Click += btnHuyBaoCao_Click;

            // Nút của Admin
            btnCapNhatTrangThai.BackColor = Color.FromArgb(22, 163, 74);
            btnCapNhatTrangThai.Cursor = Cursors.Hand;
            btnCapNhatTrangThai.FlatAppearance.BorderSize = 0;
            btnCapNhatTrangThai.FlatStyle = FlatStyle.Flat;
            btnCapNhatTrangThai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCapNhatTrangThai.ForeColor = Color.White;
            btnCapNhatTrangThai.Margin = new Padding(0, 0, 0, 10);
            btnCapNhatTrangThai.Padding = new Padding(14, 0, 0, 0);
            btnCapNhatTrangThai.Size = new Size(215, 46);
            btnCapNhatTrangThai.Text = "💾   Cập nhật trạng thái";
            btnCapNhatTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhatTrangThai.UseVisualStyleBackColor = false;
            btnCapNhatTrangThai.Click += btnCapNhatTrangThai_Click;

            btnTaiLai.BackColor = Color.FromArgb(20, 38, 60);
            btnTaiLai.Cursor = Cursors.Hand;
            btnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnTaiLai.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTaiLai.ForeColor = Color.White;
            btnTaiLai.Margin = new Padding(0, 0, 0, 10);
            btnTaiLai.Padding = new Padding(14, 0, 0, 0);
            btnTaiLai.Size = new Size(215, 46);
            btnTaiLai.Text = "🔄   Tải lại";
            btnTaiLai.TextAlign = ContentAlignment.MiddleLeft;
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;

            pnlSidebarBottom.Controls.Add(btnDong);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Padding = new Padding(14, 10, 14, 14);
            pnlSidebarBottom.Size = new Size(245, 72);

            btnDong.BackColor = Color.FromArgb(20, 38, 60);
            btnDong.Cursor = Cursors.Hand;
            btnDong.Dock = DockStyle.Fill;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnDong.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Text = "⬅   Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += (s, e) => this.Close();

            // 2. MAIN CONTENT
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panelGrid);
            pnlMain.Controls.Add(panelDetail);
            pnlMain.Controls.Add(pnlFilter);
            pnlMain.Controls.Add(panelBanner);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(18, 14, 18, 14);

            panelBanner.BackColor = Color.FromArgb(20, 38, 60);
            panelBanner.Controls.Add(lblBanner);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Size = new Size(980, 72);

            lblBanner.Dock = DockStyle.Fill;
            lblBanner.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBanner.ForeColor = Color.White;
            lblBanner.Text = "QUẢN LÝ TRẠNG THÁI & BÁO HỎNG CƠ SỞ VẬT CHẤT";
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;

            // Thanh lọc trạng thái
            pnlFilter.BackColor = Color.FromArgb(238, 242, 247);
            pnlFilter.Controls.Add(lblHuongDan);
            pnlFilter.Controls.Add(cboLocTrangThai);
            pnlFilter.Controls.Add(lblLoc);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Size = new Size(980, 48);

            lblLoc.AutoSize = true;
            lblLoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLoc.ForeColor = Color.FromArgb(30, 41, 59);
            lblLoc.Location = new Point(4, 14);
            lblLoc.Text = "Lọc trạng thái:";

            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 10F);
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Hỏng", "Cần sửa chữa", "Đang sửa chữa", "Thanh lý" });
            cboLocTrangThai.Location = new Point(125, 10);
            cboLocTrangThai.Size = new Size(190, 31);
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => LoadDanhSachTrangThai();

            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblHuongDan.ForeColor = Color.FromArgb(71, 85, 105);
            lblHuongDan.Location = new Point(335, 15);
            lblHuongDan.Text = "Chọn dòng trên bảng để xem hoặc cập nhật trạng thái.";

            // Bảng danh sách
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(dgvTrangThai);
            panelGrid.Dock = DockStyle.Fill;

            dgvTrangThai.AllowUserToAddRows = false;
            dgvTrangThai.AllowUserToDeleteRows = false;
            dgvTrangThai.AllowUserToResizeRows = false;
            styleAlt.BackColor = Color.FromArgb(248, 250, 252);
            dgvTrangThai.AlternatingRowsDefaultCellStyle = styleAlt;
            dgvTrangThai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrangThai.BackgroundColor = Color.White;
            dgvTrangThai.BorderStyle = BorderStyle.None;
            dgvTrangThai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            styleHeader.BackColor = Color.FromArgb(226, 232, 240);
            styleHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            styleHeader.ForeColor = Color.FromArgb(30, 41, 59);
            dgvTrangThai.ColumnHeadersDefaultCellStyle = styleHeader;
            dgvTrangThai.ColumnHeadersHeight = 38;
            dgvTrangThai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTrangThai.Columns.AddRange(new DataGridViewColumn[] {
                colMaCSVC, colTenCSVC, colPhong, colTrangThai,
                colSoLuongHong, colMoTa, colNguoiBao, colGhiChuAdmin
            });
            styleCell.Font = new Font("Segoe UI", 9.5F);
            styleCell.ForeColor = Color.FromArgb(30, 41, 59);
            styleCell.SelectionBackColor = Color.FromArgb(219, 234, 254);
            styleCell.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvTrangThai.DefaultCellStyle = styleCell;
            dgvTrangThai.Dock = DockStyle.Fill;
            dgvTrangThai.EnableHeadersVisualStyles = false;
            dgvTrangThai.GridColor = Color.FromArgb(226, 232, 240);
            dgvTrangThai.MultiSelect = false;
            dgvTrangThai.ReadOnly = true;
            dgvTrangThai.RowHeadersVisible = false;
            dgvTrangThai.RowTemplate.Height = 34;
            dgvTrangThai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrangThai.CellClick += dgvTrangThai_CellClick;

            colMaCSVC.DataPropertyName = "MaCSVC";
            colMaCSVC.FillWeight = 75F;
            colMaCSVC.HeaderText = "Mã CSVC";
            colMaCSVC.Name = "colMaCSVC";

            colTenCSVC.DataPropertyName = "TenCSVC";
            colTenCSVC.FillWeight = 115F;
            colTenCSVC.HeaderText = "Tên cơ sở vật chất";
            colTenCSVC.Name = "colTenCSVC";

            colPhong.DataPropertyName = "PhongKhuVuc";
            colPhong.FillWeight = 85F;
            colPhong.HeaderText = "Phòng / Khu vực";
            colPhong.Name = "colPhong";

            colTrangThai.DataPropertyName = "TinhTrang";
            colTrangThai.FillWeight = 85F;
            colTrangThai.HeaderText = "Tình trạng";
            colTrangThai.Name = "colTrangThai";

            colSoLuongHong.DataPropertyName = "SoLuongHong";
            colSoLuongHong.FillWeight = 55F;
            colSoLuongHong.HeaderText = "SL hỏng";
            colSoLuongHong.Name = "colSoLuongHong";

            colMoTa.DataPropertyName = "MoTaSuCo";
            colMoTa.FillWeight = 140F;
            colMoTa.HeaderText = "Mô tả sự cố / Ghi chú";
            colMoTa.Name = "colMoTa";

            colNguoiBao.DataPropertyName = "NguoiBaoCao";
            colNguoiBao.FillWeight = 75F;
            colNguoiBao.HeaderText = "Người báo";
            colNguoiBao.Name = "colNguoiBao";

            colGhiChuAdmin.DataPropertyName = "GhiChuAdmin";
            colGhiChuAdmin.FillWeight = 115F;
            colGhiChuAdmin.HeaderText = "Phản hồi Admin";
            colGhiChuAdmin.Name = "colGhiChuAdmin";

            // 3. PANEL CHI TIẾT
            panelDetail.BackColor = Color.FromArgb(228, 234, 242);
            panelDetail.BorderStyle = BorderStyle.FixedSingle;
            panelDetail.Controls.Add(tlpInputs);
            panelDetail.Controls.Add(lblDetail);
            panelDetail.Dock = DockStyle.Bottom;
            panelDetail.Padding = new Padding(18, 10, 18, 12);
            panelDetail.Size = new Size(980, 220);

            lblDetail.Dock = DockStyle.Top;
            lblDetail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetail.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetail.Size = new Size(942, 32);
            lblDetail.Text = "Thông tin chi tiết";

            tlpInputs.ColumnCount = 4;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpInputs.RowCount = 3;
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpInputs.Dock = DockStyle.Fill;

            lblCSVC.Anchor = AnchorStyles.Left;
            lblCSVC.AutoSize = true;
            lblCSVC.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCSVC.Text = "Thiết bị";

            cboCSVC.Dock = DockStyle.Fill;
            cboCSVC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCSVC.Font = new Font("Segoe UI", 10F);
            cboCSVC.Margin = new Padding(3, 6, 20, 6);
            cboCSVC.SelectedIndexChanged += cboCSVC_SelectedIndexChanged;

            lblSoLuongHong.Anchor = AnchorStyles.Left;
            lblSoLuongHong.AutoSize = true;
            lblSoLuongHong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoLuongHong.Text = "Số lượng hỏng";

            nudSoLuongHong.Dock = DockStyle.Fill;
            nudSoLuongHong.Font = new Font("Segoe UI", 10F);
            nudSoLuongHong.Margin = new Padding(3, 6, 3, 6);
            nudSoLuongHong.Minimum = 1;
            nudSoLuongHong.Maximum = 10000;
            nudSoLuongHong.Value = 1;

            lblMoTa.Anchor = AnchorStyles.Left;
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMoTa.Text = "Mô tả sự cố";

            txtMoTa.Dock = DockStyle.Fill;
            txtMoTa.Font = new Font("Segoe UI", 10F);
            txtMoTa.Margin = new Padding(3, 6, 20, 6);
            txtMoTa.PlaceholderText = "Nhập chi tiết tình trạng hư hỏng...";

            lblTrangThaiMoi.Anchor = AnchorStyles.Left;
            lblTrangThaiMoi.AutoSize = true;
            lblTrangThaiMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTrangThaiMoi.Text = "Trạng thái mới";

            cboTrangThaiMoi.Dock = DockStyle.Fill;
            cboTrangThaiMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiMoi.Font = new Font("Segoe UI", 10F);
            cboTrangThaiMoi.Items.AddRange(new object[] { "Đang sửa chữa", "Đang sử dụng", "Cần sửa chữa", "Hỏng", "Thanh lý" });
            cboTrangThaiMoi.Margin = new Padding(3, 6, 3, 6);

            lblGhiChuAdmin.Anchor = AnchorStyles.Left;
            lblGhiChuAdmin.AutoSize = true;
            lblGhiChuAdmin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGhiChuAdmin.Text = "Phản hồi Admin";

            txtGhiChuAdmin.Dock = DockStyle.Fill;
            txtGhiChuAdmin.Font = new Font("Segoe UI", 10F);
            txtGhiChuAdmin.Margin = new Padding(3, 6, 3, 6);
            txtGhiChuAdmin.PlaceholderText = "Admin nhập ghi chú xử lý / hẹn lịch sửa...";

            tlpInputs.Controls.Add(lblCSVC, 0, 0);
            tlpInputs.Controls.Add(cboCSVC, 1, 0);
            tlpInputs.Controls.Add(lblSoLuongHong, 2, 0);
            tlpInputs.Controls.Add(nudSoLuongHong, 3, 0);
            tlpInputs.Controls.Add(lblMoTa, 0, 1);
            tlpInputs.Controls.Add(txtMoTa, 1, 1);
            tlpInputs.Controls.Add(lblTrangThaiMoi, 2, 1);
            tlpInputs.Controls.Add(cboTrangThaiMoi, 3, 1);
            tlpInputs.Controls.Add(lblGhiChuAdmin, 0, 2);
            tlpInputs.Controls.Add(txtGhiChuAdmin, 1, 2);
            tlpInputs.SetColumnSpan(txtGhiChuAdmin, 3);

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
            pnlSidebarTop.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            panelBanner.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrangThai).EndInit();
            panelDetail.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongHong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar, pnlSidebarTop, pnlSidebarBottom, pnlMain, panelBanner, pnlFilter, panelGrid, panelDetail;
        private FlowLayoutPanel flpMenu;
        private TableLayoutPanel tlpInputs;
        private Label lblBrand, lblBanner, lblLoc, lblHuongDan, lblDetail, lblCSVC, lblSoLuongHong, lblTrangThaiMoi, lblMoTa, lblGhiChuAdmin;
        private Button btnGuiBaoCao, btnHuyBaoCao, btnCapNhatTrangThai, btnTaiLai, btnDong;
        private ComboBox cboLocTrangThai, cboCSVC, cboTrangThaiMoi;
        private NumericUpDown nudSoLuongHong;
        private TextBox txtMoTa, txtGhiChuAdmin;
        private DataGridView dgvTrangThai;
        private DataGridViewTextBoxColumn colMaCSVC, colTenCSVC, colPhong, colTrangThai, colSoLuongHong, colMoTa, colNguoiBao, colGhiChuAdmin;
    }
}