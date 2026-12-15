using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    partial class Themexcel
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
        private bool laCheDoNhung = false;
        public void CheDoNhung(Action khiQuayLai)
        {
            laCheDoNhung = true;

            // 1. Ẩn thanh sidebar trái của Themexcel vì FrmAdmin đã có sidebar rồi
            pnlSidebar.Visible = false;

            // 2. Tạo thanh nút thao tác đặt ở dưới cùng của panel4 (khối Thống kê kết quả)
            FlowLayoutPanel flpActions = new FlowLayoutPanel();
            flpActions.Dock = DockStyle.Bottom;
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.Height = 46;
            flpActions.Padding = new Padding(0, 6, 0, 0);

            // Đưa các nút từ menu trái xuống thanh nút này
            flpActions.Controls.Add(btnLuuExcel);
            flpActions.Controls.Add(btnchonFile);
            flpActions.Controls.Add(btnLuusua);
            flpActions.Controls.Add(btnSuaexcel);

            foreach (Button btn in new[] { btnSuaexcel, btnLuusua, btnchonFile, btnLuuExcel })
            {
                btn.Height = 36;
                btn.AutoSize = true;
                btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                btn.MinimumSize = new Size(145, 36);
                btn.Padding = new Padding(12, 0, 14, 0);
                btn.Margin = new Padding(10, 0, 0, 0);
            }

            // Tăng chiều cao panel4 từ 120 lên 165 để chứa vừa thanh nút mới
            panel4.Height = 165;
            panel4.Controls.Add(flpActions);

            // 3. Tạo nút "Quay lại CSVC" đặt ở góc trên bên phải tiêu đề
            Button btnQuayLai = new Button();
            btnQuayLai.Text = "⬅ Quay lại CSVC";
            btnQuayLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuayLai.ForeColor = Color.White;
            btnQuayLai.BackColor = Color.FromArgb(37, 117, 212);
            btnQuayLai.FlatStyle = FlatStyle.Flat;
            btnQuayLai.FlatAppearance.BorderSize = 0;
            btnQuayLai.Size = new Size(165, 38);
            btnQuayLai.Dock = DockStyle.Right;
            btnQuayLai.Cursor = Cursors.Hand;
            btnQuayLai.Click += (s, e) => khiQuayLai?.Invoke();

            panel1.Controls.Add(btnQuayLai);
        }
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            flpMenu = new FlowLayoutPanel();
            btnSuaexcel = new Button();
            btnLuusua = new Button();
            btnchonFile = new Button();
            btnLuuExcel = new Button();
            pnlSidebarBottom = new Panel();
            btnDong = new Button();
            pnlSidebarTop = new Panel();
            lblBrand = new Label();
            pnlMain = new Panel();
            panel2 = new Panel();
            dgvExcel = new DataGridView();
            coltenexcel = new DataGridViewTextBoxColumn();
            colloaiexcel = new DataGridViewTextBoxColumn();
            colphongexcel = new DataGridViewTextBoxColumn();
            colsoluongexcel = new DataGridViewTextBoxColumn();
            coltinhtrangexcel = new DataGridViewTextBoxColumn();
            colghichuexcel = new DataGridViewTextBoxColumn();
            colloiexcel = new DataGridViewTextBoxColumn();
            panel4 = new Panel();
            tlpStats = new TableLayoutPanel();
            label9 = new Label();
            txtTongsodong = new TextBox();
            label6 = new Label();
            txtHople = new TextBox();
            label7 = new Label();
            txtKhonghople = new TextBox();
            label5 = new Label();
            label4 = new Label();
            panel3 = new Panel();
            tlpFileInfo = new TableLayoutPanel();
            label3 = new Label();
            txtDuongdan = new TextBox();
            label8 = new Label();
            txtThongbao = new TextBox();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            pnlSidebar.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlSidebarTop.SuspendLayout();
            pnlMain.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExcel).BeginInit();
            panel4.SuspendLayout();
            tlpStats.SuspendLayout();
            panel3.SuspendLayout();
            tlpFileInfo.SuspendLayout();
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
            pnlSidebar.Size = new Size(245, 760);
            pnlSidebar.TabIndex = 0;
            // 
            // flpMenu
            // 
            flpMenu.Controls.Add(btnSuaexcel);
            flpMenu.Controls.Add(btnLuusua);
            flpMenu.Controls.Add(btnchonFile);
            flpMenu.Controls.Add(btnLuuExcel);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 84);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(14, 10, 14, 10);
            flpMenu.Size = new Size(245, 604);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            // 
            // btnSuaexcel
            // 
            btnSuaexcel.BackColor = Color.FromArgb(20, 38, 60);
            btnSuaexcel.Cursor = Cursors.Hand;
            btnSuaexcel.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnSuaexcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnSuaexcel.FlatStyle = FlatStyle.Flat;
            btnSuaexcel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSuaexcel.ForeColor = Color.White;
            btnSuaexcel.Location = new Point(14, 10);
            btnSuaexcel.Margin = new Padding(0, 0, 0, 10);
            btnSuaexcel.Name = "btnSuaexcel";
            btnSuaexcel.Padding = new Padding(14, 0, 0, 0);
            btnSuaexcel.Size = new Size(228, 46);
            btnSuaexcel.TabIndex = 8;
            btnSuaexcel.Text = "📝   Sửa dữ liệu";
            btnSuaexcel.TextAlign = ContentAlignment.MiddleLeft;
            btnSuaexcel.UseVisualStyleBackColor = false;
            btnSuaexcel.Click += btnSuaexcel_Click;
            // 
            // btnLuusua
            // 
            btnLuusua.BackColor = Color.FromArgb(217, 119, 6);
            btnLuusua.Cursor = Cursors.Hand;
            btnLuusua.FlatAppearance.BorderSize = 0;
            btnLuusua.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 95, 5);
            btnLuusua.FlatStyle = FlatStyle.Flat;
            btnLuusua.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLuusua.ForeColor = Color.White;
            btnLuusua.Location = new Point(14, 66);
            btnLuusua.Margin = new Padding(0, 0, 0, 10);
            btnLuusua.Name = "btnLuusua";
            btnLuusua.Padding = new Padding(14, 0, 0, 0);
            btnLuusua.Size = new Size(228, 46);
            btnLuusua.TabIndex = 9;
            btnLuusua.Text = "✔   Lưu chỉnh sửa";
            btnLuusua.TextAlign = ContentAlignment.MiddleLeft;
            btnLuusua.UseVisualStyleBackColor = false;
            btnLuusua.Click += btnLuusua_Click;
            // 
            // btnchonFile
            // 
            btnchonFile.BackColor = Color.Red;
            btnchonFile.Cursor = Cursors.Hand;
            btnchonFile.FlatAppearance.BorderSize = 0;
            btnchonFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 98, 182);
            btnchonFile.FlatStyle = FlatStyle.Flat;
            btnchonFile.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnchonFile.ForeColor = Color.White;
            btnchonFile.Location = new Point(14, 122);
            btnchonFile.Margin = new Padding(0, 0, 0, 10);
            btnchonFile.Name = "btnchonFile";
            btnchonFile.Padding = new Padding(14, 0, 0, 0);
            btnchonFile.Size = new Size(228, 46);
            btnchonFile.TabIndex = 0;
            btnchonFile.Text = "📂   Chọn file Excel";
            btnchonFile.TextAlign = ContentAlignment.MiddleLeft;
            btnchonFile.UseVisualStyleBackColor = false;
            btnchonFile.Click += btnchonFile_Click;
            // 
            // btnLuuExcel
            // 
            btnLuuExcel.BackColor = Color.FromArgb(22, 163, 74);
            btnLuuExcel.Cursor = Cursors.Hand;
            btnLuuExcel.FlatAppearance.BorderSize = 0;
            btnLuuExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnLuuExcel.FlatStyle = FlatStyle.Flat;
            btnLuuExcel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLuuExcel.ForeColor = Color.White;
            btnLuuExcel.Location = new Point(14, 178);
            btnLuuExcel.Margin = new Padding(0, 0, 0, 10);
            btnLuuExcel.Name = "btnLuuExcel";
            btnLuuExcel.Padding = new Padding(14, 0, 0, 0);
            btnLuuExcel.Size = new Size(228, 46);
            btnLuuExcel.TabIndex = 4;
            btnLuuExcel.Text = "💾   Lưu vào hệ thống";
            btnLuuExcel.TextAlign = ContentAlignment.MiddleLeft;
            btnLuuExcel.UseVisualStyleBackColor = false;
            btnLuuExcel.Click += btnLuuExcel_Click;
            // 
            // pnlSidebarBottom
            // 
            pnlSidebarBottom.Controls.Add(btnDong);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Location = new Point(0, 688);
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
            btnDong.Margin = new Padding(0);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(217, 48);
            btnDong.TabIndex = 5;
            btnDong.Text = "⬅   Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click_1;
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
            lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(12, 20);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(221, 54);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "NHẬP EXCEL";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panel2);
            pnlMain.Controls.Add(panel4);
            pnlMain.Controls.Add(panel3);
            pnlMain.Controls.Add(panel1);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(245, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(1055, 760);
            pnlMain.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dgvExcel);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(18, 192);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(0, 10, 0, 0);
            panel2.Size = new Size(1019, 434);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // dgvExcel
            // 
            dgvExcel.AllowUserToAddRows = false;
            dgvExcel.AllowUserToDeleteRows = false;
            dgvExcel.AllowUserToResizeRows = false;
            dgvExcel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExcel.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvExcel.BackgroundColor = Color.White;
            dgvExcel.BorderStyle = BorderStyle.None;
            dgvExcel.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExcel.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvExcel.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvExcel.ColumnHeadersHeight = 38;
            dgvExcel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExcel.Columns.AddRange(new DataGridViewColumn[] { coltenexcel, colloaiexcel, colphongexcel, colsoluongexcel, coltinhtrangexcel, colghichuexcel, colloiexcel });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvExcel.DefaultCellStyle = dataGridViewCellStyle2;
            dgvExcel.Dock = DockStyle.Fill;
            dgvExcel.EnableHeadersVisualStyles = false;
            dgvExcel.GridColor = Color.FromArgb(226, 232, 240);
            dgvExcel.Location = new Point(0, 10);
            dgvExcel.MultiSelect = false;
            dgvExcel.Name = "dgvExcel";
            dgvExcel.ReadOnly = true;
            dgvExcel.RowHeadersVisible = false;
            dgvExcel.RowHeadersWidth = 51;
            dgvExcel.RowTemplate.Height = 34;
            dgvExcel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExcel.Size = new Size(1017, 422);
            dgvExcel.TabIndex = 0;
            dgvExcel.CellContentClick += dgvExcel_CellContentClick;
            // 
            // coltenexcel
            // 
            coltenexcel.DataPropertyName = "ten";
            coltenexcel.FillWeight = 115F;
            coltenexcel.HeaderText = "Tên cơ sở";
            coltenexcel.MinimumWidth = 6;
            coltenexcel.Name = "coltenexcel";
            coltenexcel.ReadOnly = true;
            coltenexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colloaiexcel
            // 
            colloaiexcel.DataPropertyName = "loai";
            colloaiexcel.FillWeight = 85F;
            colloaiexcel.HeaderText = "Loại";
            colloaiexcel.MinimumWidth = 6;
            colloaiexcel.Name = "colloaiexcel";
            colloaiexcel.ReadOnly = true;
            colloaiexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colphongexcel
            // 
            colphongexcel.DataPropertyName = "phongkhuvuc";
            colphongexcel.FillWeight = 95F;
            colphongexcel.HeaderText = "Phòng / Khu vực";
            colphongexcel.MinimumWidth = 6;
            colphongexcel.Name = "colphongexcel";
            colphongexcel.ReadOnly = true;
            colphongexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colsoluongexcel
            // 
            colsoluongexcel.DataPropertyName = "soluong";
            colsoluongexcel.FillWeight = 65F;
            colsoluongexcel.HeaderText = "Số lượng";
            colsoluongexcel.MinimumWidth = 6;
            colsoluongexcel.Name = "colsoluongexcel";
            colsoluongexcel.ReadOnly = true;
            colsoluongexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // coltinhtrangexcel
            // 
            coltinhtrangexcel.DataPropertyName = "tinhtrang";
            coltinhtrangexcel.FillWeight = 90F;
            coltinhtrangexcel.HeaderText = "Tình trạng";
            coltinhtrangexcel.MinimumWidth = 6;
            coltinhtrangexcel.Name = "coltinhtrangexcel";
            coltinhtrangexcel.ReadOnly = true;
            coltinhtrangexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colghichuexcel
            // 
            colghichuexcel.DataPropertyName = "ghichu";
            colghichuexcel.FillWeight = 95F;
            colghichuexcel.HeaderText = "Ghi chú";
            colghichuexcel.MinimumWidth = 6;
            colghichuexcel.Name = "colghichuexcel";
            colghichuexcel.ReadOnly = true;
            colghichuexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colloiexcel
            // 
            colloiexcel.DataPropertyName = "loi";
            colloiexcel.FillWeight = 135F;
            colloiexcel.HeaderText = "Kết quả kiểm tra";
            colloiexcel.MinimumWidth = 6;
            colloiexcel.Name = "colloiexcel";
            colloiexcel.ReadOnly = true;
            colloiexcel.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(228, 234, 242);
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(tlpStats);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(18, 626);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(16, 10, 16, 10);
            panel4.Size = new Size(1019, 120);
            panel4.TabIndex = 3;
            // 
            // tlpStats
            // 
            tlpStats.ColumnCount = 7;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStats.Controls.Add(label9, 0, 0);
            tlpStats.Controls.Add(txtTongsodong, 1, 0);
            tlpStats.Controls.Add(label6, 2, 0);
            tlpStats.Controls.Add(txtHople, 3, 0);
            tlpStats.Controls.Add(label7, 4, 0);
            tlpStats.Controls.Add(txtKhonghople, 5, 0);
            tlpStats.Controls.Add(label5, 6, 0);
            tlpStats.Dock = DockStyle.Fill;
            tlpStats.Location = new Point(16, 38);
            tlpStats.Name = "tlpStats";
            tlpStats.Padding = new Padding(0, 8, 0, 4);
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.Size = new Size(985, 70);
            tlpStats.TabIndex = 1;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(30, 41, 59);
            label9.Location = new Point(3, 14);
            label9.Name = "label9";
            label9.Size = new Size(78, 46);
            label9.TabIndex = 6;
            label9.Text = "Tổng số dòng:";
            // 
            // txtTongsodong
            // 
            txtTongsodong.BackColor = Color.White;
            txtTongsodong.Dock = DockStyle.Fill;
            txtTongsodong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTongsodong.ForeColor = Color.FromArgb(15, 23, 42);
            txtTongsodong.Location = new Point(118, 18);
            txtTongsodong.Margin = new Padding(3, 10, 14, 10);
            txtTongsodong.Name = "txtTongsodong";
            txtTongsodong.Size = new Size(58, 32);
            txtTongsodong.TabIndex = 7;
            txtTongsodong.TextAlign = HorizontalAlignment.Center;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(22, 163, 74);
            label6.Location = new Point(193, 25);
            label6.Name = "label6";
            label6.Size = new Size(69, 23);
            label6.TabIndex = 3;
            label6.Text = "Hợp lệ:";
            // 
            // txtHople
            // 
            txtHople.BackColor = Color.Honeydew;
            txtHople.Dock = DockStyle.Fill;
            txtHople.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtHople.ForeColor = Color.FromArgb(21, 128, 61);
            txtHople.Location = new Point(268, 18);
            txtHople.Margin = new Padding(3, 10, 14, 10);
            txtHople.Name = "txtHople";
            txtHople.Size = new Size(58, 32);
            txtHople.TabIndex = 1;
            txtHople.TextAlign = HorizontalAlignment.Center;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(220, 38, 38);
            label7.Location = new Point(343, 14);
            label7.Name = "label7";
            label7.Size = new Size(104, 46);
            label7.TabIndex = 5;
            label7.Text = "Không hợp lệ:";
            // 
            // txtKhonghople
            // 
            txtKhonghople.BackColor = Color.MistyRose;
            txtKhonghople.Dock = DockStyle.Fill;
            txtKhonghople.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtKhonghople.ForeColor = Color.FromArgb(185, 28, 28);
            txtKhonghople.Location = new Point(458, 18);
            txtKhonghople.Margin = new Padding(3, 10, 16, 10);
            txtKhonghople.Name = "txtKhonghople";
            txtKhonghople.Size = new Size(56, 32);
            txtKhonghople.TabIndex = 4;
            txtKhonghople.TextAlign = HorizontalAlignment.Center;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            label5.ForeColor = Color.FromArgb(71, 85, 105);
            label5.Location = new Point(533, 16);
            label5.Name = "label5";
            label5.Size = new Size(440, 42);
            label5.TabIndex = 2;
            label5.Text = "💡 Nhấn \"Sửa dữ liệu\" ở thanh bên trái để chỉnh sửa trực tiếp các ô bị lỗi trước khi lưu.";
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(15, 23, 42);
            label4.Location = new Point(16, 10);
            label4.Name = "label4";
            label4.Size = new Size(985, 28);
            label4.TabIndex = 0;
            label4.Text = "Thống kê kết quả kiểm tra";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(228, 234, 242);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(tlpFileInfo);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(18, 96);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(14, 8, 14, 8);
            panel3.Size = new Size(1019, 96);
            panel3.TabIndex = 2;
            // 
            // tlpFileInfo
            // 
            tlpFileInfo.ColumnCount = 2;
            tlpFileInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpFileInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFileInfo.Controls.Add(label3, 0, 0);
            tlpFileInfo.Controls.Add(txtDuongdan, 1, 0);
            tlpFileInfo.Controls.Add(label8, 0, 1);
            tlpFileInfo.Controls.Add(txtThongbao, 1, 1);
            tlpFileInfo.Dock = DockStyle.Fill;
            tlpFileInfo.Location = new Point(14, 8);
            tlpFileInfo.Name = "tlpFileInfo";
            tlpFileInfo.RowCount = 2;
            tlpFileInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFileInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpFileInfo.Size = new Size(989, 78);
            tlpFileInfo.TabIndex = 0;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(3, 8);
            label3.Name = "label3";
            label3.Size = new Size(111, 23);
            label3.TabIndex = 3;
            label3.Text = "File đã chọn:";
            // 
            // txtDuongdan
            // 
            txtDuongdan.BackColor = Color.White;
            txtDuongdan.Dock = DockStyle.Fill;
            txtDuongdan.Font = new Font("Segoe UI", 10F);
            txtDuongdan.Location = new Point(148, 4);
            txtDuongdan.Margin = new Padding(3, 4, 3, 4);
            txtDuongdan.Name = "txtDuongdan";
            txtDuongdan.PlaceholderText = "Chưa chọn tệp Excel (.xlsx, .xls)...";
            txtDuongdan.Size = new Size(838, 30);
            txtDuongdan.TabIndex = 1;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(30, 41, 59);
            label8.Location = new Point(3, 39);
            label8.Name = "label8";
            label8.Size = new Size(137, 39);
            label8.TabIndex = 4;
            label8.Text = "Trạng thái kiểm tra:";
            label8.Click += label8_Click;
            // 
            // txtThongbao
            // 
            txtThongbao.BackColor = Color.White;
            txtThongbao.Dock = DockStyle.Fill;
            txtThongbao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtThongbao.Location = new Point(148, 43);
            txtThongbao.Margin = new Padding(3, 4, 3, 4);
            txtThongbao.Name = "txtThongbao";
            txtThongbao.PlaceholderText = "Kết quả kiểm tra dữ liệu sẽ hiển thị tại đây...";
            txtThongbao.Size = new Size(838, 30);
            txtThongbao.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(20, 38, 60);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(18, 14);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 10, 16, 10);
            panel1.Size = new Size(1019, 82);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(180, 198, 220);
            label2.Location = new Point(16, 46);
            label2.Name = "label2";
            label2.Size = new Size(987, 26);
            label2.TabIndex = 1;
            label2.Text = "Chọn file Excel, kiểm tra tính hợp lệ của dữ liệu và lưu vào hệ thống";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(16, 10);
            label1.Name = "label1";
            label1.Size = new Size(987, 36);
            label1.TabIndex = 0;
            label1.Text = "NHẬP DỮ LIỆU TỪ EXCEL";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Themexcel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 760);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1080, 650);
            Name = "Themexcel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập dữ liệu từ Excel";
            pnlSidebar.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlSidebarTop.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExcel).EndInit();
            panel4.ResumeLayout(false);
            tlpStats.ResumeLayout(false);
            tlpStats.PerformLayout();
            panel3.ResumeLayout(false);
            tlpFileInfo.ResumeLayout(false);
            tlpFileInfo.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlSidebarTop;
        private Label lblBrand;
        private FlowLayoutPanel flpMenu;
        private Panel pnlSidebarBottom;

        private Panel pnlMain;
        private TableLayoutPanel tlpFileInfo;
        private TableLayoutPanel tlpStats;

        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private Panel panel3;
        private Panel panel4;
        private Label label3;
        private TextBox txtThongbao;
        private TextBox txtDuongdan;
        private Button btnchonFile;
        private DataGridView dgvExcel;
        private Label label4;
        private Button btnLuuExcel;
        private Button btnDong;
        private Label label5;
        private TextBox txtHople;
        private TextBox txtTongsodong;
        private Label label9;
        private Label label7;
        private TextBox txtKhonghople;
        private Label label6;
        private Label label8;
        private Button btnLuusua;
        private Button btnSuaexcel;
        private DataGridViewTextBoxColumn coltenexcel;
        private DataGridViewTextBoxColumn colloaiexcel;
        private DataGridViewTextBoxColumn colphongexcel;
        private DataGridViewTextBoxColumn colsoluongexcel;
        private DataGridViewTextBoxColumn coltinhtrangexcel;
        private DataGridViewTextBoxColumn colghichuexcel;
        private DataGridViewTextBoxColumn colloiexcel;
    }
}