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
            pnlMain = new Panel();
            panelGrid = new Panel();
            dgvYeuCau = new DataGridView();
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
            flpDetailButtons = new FlowLayoutPanel();
            btnDong = new Button();
            btnTaiLai = new Button();
            btnTuChoi = new Button();
            btnDuyet = new Button();
            panelBanner = new Panel();
            lblBanner = new Label();
            pnlMain.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvYeuCau).BeginInit();
            panelDetail.SuspendLayout();
            tlpInputs.SuspendLayout();
            flpDetailButtons.SuspendLayout();
            panelBanner.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panelGrid);
            pnlMain.Controls.Add(panelDetail);
            pnlMain.Controls.Add(panelBanner);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(1368, 829);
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
            panelGrid.Size = new Size(1332, 454);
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
            dgvYeuCau.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvYeuCau.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvYeuCau.ColumnHeadersHeight = 38;
            dgvYeuCau.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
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
            dgvYeuCau.Location = new Point(0, 0);
            dgvYeuCau.MultiSelect = false;
            dgvYeuCau.Name = "dgvYeuCau";
            dgvYeuCau.ReadOnly = true;
            dgvYeuCau.RowHeadersVisible = false;
            dgvYeuCau.RowHeadersWidth = 51;
            dgvYeuCau.RowTemplate.Height = 34;
            dgvYeuCau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvYeuCau.Size = new Size(1330, 452);
            dgvYeuCau.TabIndex = 0;
            dgvYeuCau.CellClick += dgvYeuCau_CellClick;
            // 
            // panelDetail
            // 
            panelDetail.BackColor = Color.FromArgb(228, 234, 242);
            panelDetail.BorderStyle = BorderStyle.FixedSingle;
            panelDetail.Controls.Add(tlpInputs);
            panelDetail.Controls.Add(lblDetail);
            panelDetail.Controls.Add(flpDetailButtons);
            panelDetail.Dock = DockStyle.Bottom;
            panelDetail.Location = new Point(18, 540);
            panelDetail.Name = "panelDetail";
            panelDetail.Padding = new Padding(18, 10, 18, 12);
            panelDetail.Size = new Size(1332, 275);
            panelDetail.TabIndex = 1;
            // 
            // tlpInputs
            // 
            tlpInputs.ColumnCount = 4;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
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
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tlpInputs.Size = new Size(1294, 167);
            tlpInputs.TabIndex = 0;
            // 
            // lblTenDN
            // 
            lblTenDN.Anchor = AnchorStyles.Left;
            lblTenDN.AutoSize = true;
            lblTenDN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTenDN.ForeColor = Color.FromArgb(30, 41, 59);
            lblTenDN.Location = new Point(3, 17);
            lblTenDN.Name = "lblTenDN";
            lblTenDN.Size = new Size(128, 23);
            lblTenDN.TabIndex = 0;
            lblTenDN.Text = "Tên đăng nhập";
            // 
            // txtTenDN
            // 
            txtTenDN.BackColor = Color.FromArgb(241, 245, 249);
            txtTenDN.Dock = DockStyle.Fill;
            txtTenDN.Font = new Font("Segoe UI", 10F);
            txtTenDN.Location = new Point(148, 12);
            txtTenDN.Margin = new Padding(3, 12, 28, 12);
            txtTenDN.Name = "txtTenDN";
            txtTenDN.ReadOnly = true;
            txtTenDN.Size = new Size(423, 30);
            txtTenDN.TabIndex = 1;
            // 
            // lblGmail
            // 
            lblGmail.Anchor = AnchorStyles.Left;
            lblGmail.AutoSize = true;
            lblGmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGmail.ForeColor = Color.FromArgb(30, 41, 59);
            lblGmail.Location = new Point(3, 75);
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
            txtGmail.Location = new Point(148, 70);
            txtGmail.Margin = new Padding(3, 12, 28, 12);
            txtGmail.Name = "txtGmail";
            txtGmail.ReadOnly = true;
            txtGmail.Size = new Size(423, 30);
            txtGmail.TabIndex = 3;
            // 
            // lblMatKhauMoi
            // 
            lblMatKhauMoi.Anchor = AnchorStyles.Left;
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMatKhauMoi.ForeColor = Color.FromArgb(30, 41, 59);
            lblMatKhauMoi.Location = new Point(602, 17);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Size = new Size(123, 23);
            lblMatKhauMoi.TabIndex = 4;
            lblMatKhauMoi.Text = "Mật khẩu mới";
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Dock = DockStyle.Fill;
            txtMatKhauMoi.Font = new Font("Segoe UI", 10F);
            txtMatKhauMoi.Location = new Point(742, 12);
            txtMatKhauMoi.Margin = new Padding(3, 12, 3, 12);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.PlaceholderText = "Nhập mật khẩu mới cho User...";
            txtMatKhauMoi.Size = new Size(549, 30);
            txtMatKhauMoi.TabIndex = 5;
            // 
            // btnTaoMK
            // 
            btnTaoMK.BackColor = Color.FromArgb(37, 117, 212);
            btnTaoMK.Cursor = Cursors.Hand;
            btnTaoMK.FlatAppearance.BorderSize = 0;
            btnTaoMK.FlatStyle = FlatStyle.Flat;
            btnTaoMK.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTaoMK.ForeColor = Color.White;
            btnTaoMK.Location = new Point(742, 68);
            btnTaoMK.Margin = new Padding(3, 10, 3, 10);
            btnTaoMK.Name = "btnTaoMK";
            btnTaoMK.Size = new Size(210, 36);
            btnTaoMK.TabIndex = 6;
            btnTaoMK.Text = "🎲   Tạo MK ngẫu nhiên";
            btnTaoMK.UseVisualStyleBackColor = false;
            btnTaoMK.Click += btnTaoMK_Click;
            // 
            // lblGhiChuMK
            // 
            lblGhiChuMK.Anchor = AnchorStyles.Left;
            lblGhiChuMK.AutoSize = true;
            tlpInputs.SetColumnSpan(lblGhiChuMK, 4);
            lblGhiChuMK.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblGhiChuMK.ForeColor = Color.FromArgb(71, 85, 105);
            lblGhiChuMK.Location = new Point(3, 131);
            lblGhiChuMK.Name = "lblGhiChuMK";
            lblGhiChuMK.Size = new Size(503, 21);
            lblGhiChuMK.TabIndex = 7;
            lblGhiChuMK.Text = "• Mật khẩu mới: tối thiểu 8 ký tự, gồm chữ hoa, chữ số và ký tự đặc biệt.";
            // 
            // lblDetail
            // 
            lblDetail.Dock = DockStyle.Top;
            lblDetail.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblDetail.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetail.Location = new Point(18, 10);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(1294, 32);
            lblDetail.TabIndex = 1;
            lblDetail.Text = "Cấp lại mật khẩu cho yêu cầu đang chọn";
            lblDetail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpDetailButtons
            // 
            flpDetailButtons.Controls.Add(btnDong);
            flpDetailButtons.Controls.Add(btnTaiLai);
            flpDetailButtons.Controls.Add(btnTuChoi);
            flpDetailButtons.Controls.Add(btnDuyet);
            flpDetailButtons.Dock = DockStyle.Bottom;
            flpDetailButtons.FlowDirection = FlowDirection.RightToLeft;
            flpDetailButtons.Location = new Point(18, 209);
            flpDetailButtons.Name = "flpDetailButtons";
            flpDetailButtons.Padding = new Padding(0, 6, 0, 0);
            flpDetailButtons.Size = new Size(1294, 52);
            flpDetailButtons.TabIndex = 2;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(108, 122, 137);
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(1179, 6);
            btnDong.Margin = new Padding(10, 0, 0, 0);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(115, 36);
            btnDong.TabIndex = 3;
            btnDong.Text = "⬅   Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.FromArgb(71, 85, 105);
            btnTaiLai.Cursor = Cursors.Hand;
            btnTaiLai.FlatAppearance.BorderSize = 0;
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTaiLai.ForeColor = Color.White;
            btnTaiLai.Location = new Point(1034, 6);
            btnTaiLai.Margin = new Padding(10, 0, 0, 0);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(135, 36);
            btnTaiLai.TabIndex = 2;
            btnTaiLai.Text = "🔄   Tải lại";
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.FromArgb(185, 28, 28);
            btnTuChoi.Cursor = Cursors.Hand;
            btnTuChoi.FlatAppearance.BorderSize = 0;
            btnTuChoi.FlatStyle = FlatStyle.Flat;
            btnTuChoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTuChoi.ForeColor = Color.White;
            btnTuChoi.Location = new Point(852, 6);
            btnTuChoi.Margin = new Padding(10, 0, 0, 0);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(172, 36);
            btnTuChoi.TabIndex = 1;
            btnTuChoi.Text = "✖   Từ chối yêu cầu";
            btnTuChoi.UseVisualStyleBackColor = false;
            btnTuChoi.Click += btnTuChoi_Click;
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.FromArgb(22, 163, 74);
            btnDuyet.Cursor = Cursors.Hand;
            btnDuyet.FlatAppearance.BorderSize = 0;
            btnDuyet.FlatStyle = FlatStyle.Flat;
            btnDuyet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(657, 6);
            btnDuyet.Margin = new Padding(10, 0, 0, 0);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Size = new Size(185, 36);
            btnDuyet.TabIndex = 0;
            btnDuyet.Text = "✔   Duyệt & Cấp MK";
            btnDuyet.UseVisualStyleBackColor = false;
            btnDuyet.Click += btnDuyet_Click;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(20, 38, 60);
            panelBanner.Controls.Add(lblBanner);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(18, 14);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(1332, 72);
            panelBanner.TabIndex = 2;
            // 
            // lblBanner
            // 
            lblBanner.Dock = DockStyle.Fill;
            lblBanner.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblBanner.ForeColor = Color.White;
            lblBanner.Location = new Point(0, 0);
            lblBanner.Name = "lblBanner";
            lblBanner.Size = new Size(1332, 72);
            lblBanner.TabIndex = 0;
            lblBanner.Text = "QUẢN LÝ PHÊ DUYỆT QUÊN MẬT KHẨU";
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmPheDuyetMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1368, 829);
            Controls.Add(pnlMain);
            MinimumSize = new Size(980, 580);
            Name = "FrmPheDuyetMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phê duyệt yêu cầu quên mật khẩu";
            pnlMain.ResumeLayout(false);
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvYeuCau).EndInit();
            panelDetail.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            flpDetailButtons.ResumeLayout(false);
            panelBanner.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain, panelBanner, panelGrid, panelDetail;
        private FlowLayoutPanel flpDetailButtons;
        private TableLayoutPanel tlpInputs;
        private Label lblBanner, lblDetail, lblTenDN, lblGmail, lblMatKhauMoi, lblGhiChuMK;
        private Button btnDuyet, btnTuChoi, btnTaiLai, btnDong, btnTaoMK;
        private TextBox txtTenDN, txtGmail, txtMatKhauMoi;
        private DataGridView dgvYeuCau;
        private DataGridViewTextBoxColumn colMaYC, colMaTK, colTenDN, colGmail, colNgayYC, colTrangThai;
    }
}