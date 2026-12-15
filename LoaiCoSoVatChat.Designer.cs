using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyCoSoVatChat
{
    partial class LoaiCoSoVatChat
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

        private void loadLoai()
        {
            string sql = @"
    SELECT MaLoai, TenLoai
    FROM LoaiCoSoVatChat
    ORDER BY TRY_CONVERT(INT, SUBSTRING(MaLoai, 5, 10)) ASC";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dgvLoaicosovatchat.AutoGenerateColumns = false;
                        dgvLoaicosovatchat.DataSource = dt;

                        dgvLoaicosovatchat.ClearSelection();
                        dgvLoaicosovatchat.CurrentCell = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại cơ sở vật chất: " + ex.Message);
            }
        }
        public void CheDoNhung(Action khiQuayLai)
        {
            // Ẩn thanh sidebar bên trái của form Loại vì FrmAdmin đã có sidebar rồi
            pnlSidebar.Visible = false;

            // Đưa các nút Thêm, Cập nhật, Xóa, Làm trống xuống thanh nút bấm bên dưới để dễ thao tác
            flpDetailButtons.Controls.Add(btnLamtrong);
            flpDetailButtons.Controls.Add(btnXoaloai);
            flpDetailButtons.Controls.Add(btnCapnhatloai);
            flpDetailButtons.Controls.Add(btnThemloai);

            // Chỉnh kích thước các nút vừa đưa xuống cho đồng đều với nút Lưu / Hủy
            foreach (Button btn in new[] { btnThemloai, btnCapnhatloai, btnXoaloai, btnLamtrong })
            {
                btn.Size = new Size(125, 36);
                btn.Padding = new Padding(8, 0, 0, 0);
                btn.Margin = new Padding(10, 0, 0, 0);
            }

            // Tạo nút "Quay lại" đặt ở góc trên bên phải tiêu đề để quay về Danh sách CSVC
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

            panel2.Padding = new Padding(12);
            panel2.Controls.Add(btnQuayLai);
        }
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            flpMenu = new FlowLayoutPanel();
            btnThemloai = new Button();
            btnCapnhatloai = new Button();
            btnXoaloai = new Button();
            btnLamtrong = new Button();
            pnlSidebarBottom = new Panel();
            btnThoatdangnhap = new Button();
            pnlSidebarTop = new Panel();
            lblBrand = new Label();
            pnlMain = new Panel();
            panel1 = new Panel();
            dgvLoaicosovatchat = new DataGridView();
            colMaloai = new DataGridViewTextBoxColumn();
            colTenloai = new DataGridViewTextBoxColumn();
            panel3 = new Panel();
            tlpInputs = new TableLayoutPanel();
            label2 = new Label();
            txtMaloai = new TextBox();
            label3 = new Label();
            txtTenloai = new TextBox();
            flpDetailButtons = new FlowLayoutPanel();
            btnThoatloai = new Button();
            btnLuuloai = new Button();
            lblDetailTitle = new Label();
            panel2 = new Panel();
            label1 = new Label();
            pnlSidebar.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlSidebarBottom.SuspendLayout();
            pnlSidebarTop.SuspendLayout();
            pnlMain.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaicosovatchat).BeginInit();
            panel3.SuspendLayout();
            tlpInputs.SuspendLayout();
            flpDetailButtons.SuspendLayout();
            panel2.SuspendLayout();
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
            pnlSidebar.TabIndex = 0;
            // 
            // flpMenu
            // 
            flpMenu.Controls.Add(btnThemloai);
            flpMenu.Controls.Add(btnCapnhatloai);
            flpMenu.Controls.Add(btnXoaloai);
            flpMenu.Controls.Add(btnLamtrong);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 84);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(14, 10, 14, 10);
            flpMenu.Size = new Size(245, 524);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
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
            btnThemloai.Location = new Point(14, 10);
            btnThemloai.Margin = new Padding(0, 0, 0, 10);
            btnThemloai.Name = "btnThemloai";
            btnThemloai.Padding = new Padding(14, 0, 0, 0);
            btnThemloai.Size = new Size(215, 46);
            btnThemloai.TabIndex = 2;
            btnThemloai.Text = "➕   Thêm mới";
            btnThemloai.TextAlign = ContentAlignment.MiddleLeft;
            btnThemloai.UseVisualStyleBackColor = false;
            btnThemloai.Click += btnThemloai_Click;
            // 
            // btnCapnhatloai
            // 
            btnCapnhatloai.BackColor = Color.FromArgb(20, 38, 60);
            btnCapnhatloai.Cursor = Cursors.Hand;
            btnCapnhatloai.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnCapnhatloai.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnCapnhatloai.FlatStyle = FlatStyle.Flat;
            btnCapnhatloai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCapnhatloai.ForeColor = Color.White;
            btnCapnhatloai.Location = new Point(14, 66);
            btnCapnhatloai.Margin = new Padding(0, 0, 0, 10);
            btnCapnhatloai.Name = "btnCapnhatloai";
            btnCapnhatloai.Padding = new Padding(14, 0, 0, 0);
            btnCapnhatloai.Size = new Size(215, 46);
            btnCapnhatloai.TabIndex = 3;
            btnCapnhatloai.Text = "📝   Cập nhật";
            btnCapnhatloai.TextAlign = ContentAlignment.MiddleLeft;
            btnCapnhatloai.UseVisualStyleBackColor = false;
            btnCapnhatloai.Click += btnCapnhatloai_Click;
            // 
            // btnXoaloai
            // 
            btnXoaloai.BackColor = Color.FromArgb(20, 38, 60);
            btnXoaloai.Cursor = Cursors.Hand;
            btnXoaloai.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnXoaloai.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnXoaloai.FlatStyle = FlatStyle.Flat;
            btnXoaloai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXoaloai.ForeColor = Color.White;
            btnXoaloai.Location = new Point(14, 122);
            btnXoaloai.Margin = new Padding(0, 0, 0, 10);
            btnXoaloai.Name = "btnXoaloai";
            btnXoaloai.Padding = new Padding(14, 0, 0, 0);
            btnXoaloai.Size = new Size(215, 46);
            btnXoaloai.TabIndex = 4;
            btnXoaloai.Text = "🗑   Xóa";
            btnXoaloai.TextAlign = ContentAlignment.MiddleLeft;
            btnXoaloai.UseVisualStyleBackColor = false;
            btnXoaloai.Click += btnXoaloai_Click;
            // 
            // btnLamtrong
            // 
            btnLamtrong.BackColor = Color.FromArgb(20, 38, 60);
            btnLamtrong.Cursor = Cursors.Hand;
            btnLamtrong.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnLamtrong.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 58, 88);
            btnLamtrong.FlatStyle = FlatStyle.Flat;
            btnLamtrong.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLamtrong.ForeColor = Color.White;
            btnLamtrong.Location = new Point(14, 178);
            btnLamtrong.Margin = new Padding(0, 0, 0, 10);
            btnLamtrong.Name = "btnLamtrong";
            btnLamtrong.Padding = new Padding(14, 0, 0, 0);
            btnLamtrong.Size = new Size(215, 46);
            btnLamtrong.TabIndex = 7;
            btnLamtrong.Text = "🔄   Làm trống";
            btnLamtrong.TextAlign = ContentAlignment.MiddleLeft;
            btnLamtrong.UseVisualStyleBackColor = false;
            btnLamtrong.Click += btnLamtrong_Click;
            // 
            // pnlSidebarBottom
            // 
            pnlSidebarBottom.Controls.Add(btnThoatdangnhap);
            pnlSidebarBottom.Dock = DockStyle.Bottom;
            pnlSidebarBottom.Location = new Point(0, 608);
            pnlSidebarBottom.Name = "pnlSidebarBottom";
            pnlSidebarBottom.Padding = new Padding(14, 10, 14, 14);
            pnlSidebarBottom.Size = new Size(245, 72);
            pnlSidebarBottom.TabIndex = 1;
            // 
            // btnThoatdangnhap
            // 
            btnThoatdangnhap.BackColor = Color.FromArgb(20, 38, 60);
            btnThoatdangnhap.Cursor = Cursors.Hand;
            btnThoatdangnhap.Dock = DockStyle.Fill;
            btnThoatdangnhap.FlatAppearance.BorderColor = Color.FromArgb(72, 95, 122);
            btnThoatdangnhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnThoatdangnhap.FlatStyle = FlatStyle.Flat;
            btnThoatdangnhap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThoatdangnhap.ForeColor = Color.White;
            btnThoatdangnhap.Location = new Point(14, 10);
            btnThoatdangnhap.Margin = new Padding(0);
            btnThoatdangnhap.Name = "btnThoatdangnhap";
            btnThoatdangnhap.Size = new Size(217, 48);
            btnThoatdangnhap.TabIndex = 10;
            btnThoatdangnhap.Text = "⬅   Đóng";
            btnThoatdangnhap.UseVisualStyleBackColor = false;
            btnThoatdangnhap.Click += btnThoatdangnhap_Click;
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
            lblBrand.Text = "LOẠI CSVC";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panel1);
            pnlMain.Controls.Add(panel3);
            pnlMain.Controls.Add(panel2);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(245, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(885, 680);
            pnlMain.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dgvLoaicosovatchat);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(18, 86);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 10, 0, 0);
            panel1.Size = new Size(849, 365);
            panel1.TabIndex = 0;
            // 
            // dgvLoaicosovatchat
            // 
            dgvLoaicosovatchat.AllowUserToAddRows = false;
            dgvLoaicosovatchat.AllowUserToDeleteRows = false;
            dgvLoaicosovatchat.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvLoaicosovatchat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLoaicosovatchat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaicosovatchat.BackgroundColor = Color.White;
            dgvLoaicosovatchat.BorderStyle = BorderStyle.None;
            dgvLoaicosovatchat.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoaicosovatchat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLoaicosovatchat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLoaicosovatchat.ColumnHeadersHeight = 38;
            dgvLoaicosovatchat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLoaicosovatchat.Columns.AddRange(new DataGridViewColumn[] { colMaloai, colTenloai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLoaicosovatchat.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLoaicosovatchat.Dock = DockStyle.Fill;
            dgvLoaicosovatchat.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvLoaicosovatchat.EnableHeadersVisualStyles = false;
            dgvLoaicosovatchat.GridColor = Color.FromArgb(226, 232, 240);
            dgvLoaicosovatchat.Location = new Point(0, 10);
            dgvLoaicosovatchat.MultiSelect = false;
            dgvLoaicosovatchat.Name = "dgvLoaicosovatchat";
            dgvLoaicosovatchat.ReadOnly = true;
            dgvLoaicosovatchat.RowHeadersVisible = false;
            dgvLoaicosovatchat.RowHeadersWidth = 51;
            dgvLoaicosovatchat.RowTemplate.Height = 34;
            dgvLoaicosovatchat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaicosovatchat.Size = new Size(847, 353);
            dgvLoaicosovatchat.TabIndex = 0;
            dgvLoaicosovatchat.CellClick += dgvLoaicosovatchat_CellClick;
            dgvLoaicosovatchat.CellContentClick += dgvLoaicosovatchat_CellContentClick;
            // 
            // colMaloai
            // 
            colMaloai.DataPropertyName = "maloai";
            colMaloai.FillWeight = 35F;
            colMaloai.HeaderText = "Mã loại";
            colMaloai.MinimumWidth = 6;
            colMaloai.Name = "colMaloai";
            colMaloai.ReadOnly = true;
            colMaloai.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenloai
            // 
            colTenloai.DataPropertyName = "tenloai";
            colTenloai.FillWeight = 65F;
            colTenloai.HeaderText = "Tên loại cơ sở vật chất";
            colTenloai.MinimumWidth = 6;
            colTenloai.Name = "colTenloai";
            colTenloai.ReadOnly = true;
            colTenloai.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(228, 234, 242);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(tlpInputs);
            panel3.Controls.Add(flpDetailButtons);
            panel3.Controls.Add(lblDetailTitle);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(18, 451);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(18, 10, 18, 12);
            panel3.Size = new Size(849, 215);
            panel3.TabIndex = 2;
            // 
            // tlpInputs
            // 
            tlpInputs.ColumnCount = 2;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInputs.Controls.Add(label2, 0, 0);
            tlpInputs.Controls.Add(txtMaloai, 1, 0);
            tlpInputs.Controls.Add(label3, 0, 1);
            tlpInputs.Controls.Add(txtTenloai, 1, 1);
            tlpInputs.Dock = DockStyle.Fill;
            tlpInputs.Location = new Point(18, 42);
            tlpInputs.Name = "tlpInputs";
            tlpInputs.RowCount = 2;
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpInputs.Size = new Size(811, 115);
            tlpInputs.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 41, 59);
            label2.Location = new Point(3, 17);
            label2.Name = "label2";
            label2.Size = new Size(69, 23);
            label2.TabIndex = 0;
            label2.Text = "Mã loại";
            label2.Click += label2_Click;
            // 
            // txtMaloai
            // 
            txtMaloai.BackColor = Color.FromArgb(241, 245, 249);
            txtMaloai.Dock = DockStyle.Fill;
            txtMaloai.Font = new Font("Segoe UI", 10.5F);
            txtMaloai.Location = new Point(118, 12);
            txtMaloai.Margin = new Padding(3, 12, 3, 12);
            txtMaloai.Name = "txtMaloai";
            txtMaloai.Size = new Size(690, 31);
            txtMaloai.TabIndex = 8;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(3, 74);
            label3.Name = "label3";
            label3.Size = new Size(71, 23);
            label3.TabIndex = 1;
            label3.Text = "Tên loại";
            // 
            // txtTenloai
            // 
            txtTenloai.Dock = DockStyle.Fill;
            txtTenloai.Font = new Font("Segoe UI", 10.5F);
            txtTenloai.Location = new Point(118, 69);
            txtTenloai.Margin = new Padding(3, 12, 3, 12);
            txtTenloai.Name = "txtTenloai";
            txtTenloai.Size = new Size(690, 31);
            txtTenloai.TabIndex = 9;
            txtTenloai.TextChanged += textBox2_TextChanged;
            // 
            // flpDetailButtons
            // 
            flpDetailButtons.Controls.Add(btnThoatloai);
            flpDetailButtons.Controls.Add(btnLuuloai);
            flpDetailButtons.Dock = DockStyle.Bottom;
            flpDetailButtons.FlowDirection = FlowDirection.RightToLeft;
            flpDetailButtons.Location = new Point(18, 157);
            flpDetailButtons.Name = "flpDetailButtons";
            flpDetailButtons.Padding = new Padding(0, 6, 0, 0);
            flpDetailButtons.Size = new Size(811, 44);
            flpDetailButtons.TabIndex = 2;
            // 
            // btnThoatloai
            // 
            btnThoatloai.BackColor = Color.FromArgb(108, 122, 137);
            btnThoatloai.Cursor = Cursors.Hand;
            btnThoatloai.FlatAppearance.BorderSize = 0;
            btnThoatloai.FlatStyle = FlatStyle.Flat;
            btnThoatloai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThoatloai.ForeColor = Color.White;
            btnThoatloai.Location = new Point(709, 6);
            btnThoatloai.Margin = new Padding(10, 0, 0, 0);
            btnThoatloai.Name = "btnThoatloai";
            btnThoatloai.Size = new Size(102, 36);
            btnThoatloai.TabIndex = 6;
            btnThoatloai.Text = "Hủy";
            btnThoatloai.UseVisualStyleBackColor = false;
            btnThoatloai.Click += button5_Click;
            // 
            // btnLuuloai
            // 
            btnLuuloai.BackColor = Color.FromArgb(37, 117, 212);
            btnLuuloai.Cursor = Cursors.Hand;
            btnLuuloai.FlatAppearance.BorderSize = 0;
            btnLuuloai.FlatStyle = FlatStyle.Flat;
            btnLuuloai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuuloai.ForeColor = Color.White;
            btnLuuloai.Location = new Point(597, 6);
            btnLuuloai.Margin = new Padding(10, 0, 0, 0);
            btnLuuloai.Name = "btnLuuloai";
            btnLuuloai.Size = new Size(102, 36);
            btnLuuloai.TabIndex = 5;
            btnLuuloai.Text = "Lưu";
            btnLuuloai.UseVisualStyleBackColor = false;
            btnLuuloai.Click += btnLuuloai_Click;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetailTitle.Location = new Point(18, 10);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(811, 32);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "Thông tin loại cơ sở vật chất";
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(20, 38, 60);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(18, 14);
            panel2.Name = "panel2";
            panel2.Size = new Size(849, 72);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(849, 72);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ LOẠI CƠ SỞ VẬT CHẤT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // LoaiCoSoVatChat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1130, 680);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(920, 580);
            Name = "LoaiCoSoVatChat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý loại cơ sở vật chất";
            pnlSidebar.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlSidebarBottom.ResumeLayout(false);
            pnlSidebarTop.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaicosovatchat).EndInit();
            panel3.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            flpDetailButtons.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlSidebarTop;
        private Label lblBrand;
        private FlowLayoutPanel flpMenu;
        private Panel pnlSidebarBottom;

        private Panel pnlMain;
        private TableLayoutPanel tlpInputs;
        private FlowLayoutPanel flpDetailButtons;
        private Label lblDetailTitle;

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel panel3;
        private DataGridView dgvLoaicosovatchat;
        private TextBox txtTenloai;
        private TextBox txtMaloai;
        private Button btnLamtrong;
        private Button btnThoatloai;
        private Button btnLuuloai;
        private Button btnXoaloai;
        private Button btnCapnhatloai;
        private Button btnThemloai;
        private Label label3;
        private Label label2;
        private Button btnThoatdangnhap;
        private DataGridViewTextBoxColumn colMaloai;
        private DataGridViewTextBoxColumn colTenloai;
    }
}