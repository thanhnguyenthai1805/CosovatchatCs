using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    partial class FrmTaikhoan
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
            panel1 = new Panel();
            dgvTaikhoan = new DataGridView();
            colMataikhoan = new DataGridViewTextBoxColumn();
            colTendangnhap = new DataGridViewTextBoxColumn();
            colGmail = new DataGridViewTextBoxColumn();
            colMatkhau = new DataGridViewTextBoxColumn();
            colVaitro = new DataGridViewTextBoxColumn();
            colNgaytao = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            tlpInputs = new TableLayoutPanel();
            label2 = new Label();
            txtMataikhoan = new TextBox();
            label3 = new Label();
            txtTendangnhap = new TextBox();
            lblGmail = new Label();
            txtGmail = new TextBox();
            label4 = new Label();
            txtMatkhau = new TextBox();
            label6 = new Label();
            cboVaitro = new ComboBox();
            label7 = new Label();
            txtNgaytao = new TextBox();
            pnlPasswordNotes = new Panel();
            label5 = new Label();
            label10 = new Label();
            label11 = new Label();
            flpDetailButtons = new FlowLayoutPanel();
            BtnThoatTk = new Button();
            BtnLuuTk = new Button();
            BtnLamtrongTk = new Button();
            BTnXoaTk = new Button();
            BtnSuaTk = new Button();
            BtnThemTK = new Button();
            label1 = new Label();
            panel5 = new Panel();
            label9 = new Label();
            BtnExit = new Button();
            pnlMain.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaikhoan).BeginInit();
            panel2.SuspendLayout();
            tlpInputs.SuspendLayout();
            pnlPasswordNotes.SuspendLayout();
            flpDetailButtons.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(238, 242, 247);
            pnlMain.Controls.Add(panel1);
            pnlMain.Controls.Add(panel2);
            pnlMain.Controls.Add(panel5);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(18, 14, 18, 14);
            pnlMain.Size = new Size(1368, 829);
            pnlMain.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dgvTaikhoan);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(18, 86);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 10, 0, 0);
            panel1.Size = new Size(1332, 424);
            panel1.TabIndex = 0;
            // 
            // dgvTaikhoan
            // 
            dgvTaikhoan.AllowUserToAddRows = false;
            dgvTaikhoan.AllowUserToDeleteRows = false;
            dgvTaikhoan.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvTaikhoan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTaikhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaikhoan.BackgroundColor = Color.White;
            dgvTaikhoan.BorderStyle = BorderStyle.None;
            dgvTaikhoan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTaikhoan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTaikhoan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTaikhoan.ColumnHeadersHeight = 38;
            dgvTaikhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTaikhoan.Columns.AddRange(new DataGridViewColumn[] { colMataikhoan, colTendangnhap, colGmail, colMatkhau, colVaitro, colNgaytao });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTaikhoan.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTaikhoan.Dock = DockStyle.Fill;
            dgvTaikhoan.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvTaikhoan.EnableHeadersVisualStyles = false;
            dgvTaikhoan.GridColor = Color.FromArgb(226, 232, 240);
            dgvTaikhoan.Location = new Point(0, 10);
            dgvTaikhoan.MultiSelect = false;
            dgvTaikhoan.Name = "dgvTaikhoan";
            dgvTaikhoan.ReadOnly = true;
            dgvTaikhoan.RowHeadersVisible = false;
            dgvTaikhoan.RowHeadersWidth = 51;
            dgvTaikhoan.RowTemplate.Height = 34;
            dgvTaikhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaikhoan.Size = new Size(1330, 412);
            dgvTaikhoan.TabIndex = 0;
            dgvTaikhoan.CellClick += dgvTaikhoan_CellClick;
            dgvTaikhoan.CellContentClick += dgvTaikhoan_CellClick;
            // 
            // colMataikhoan
            // 
            colMataikhoan.DataPropertyName = "mataikhoan";
            colMataikhoan.FillWeight = 65F;
            colMataikhoan.HeaderText = "Mã tài khoản";
            colMataikhoan.MinimumWidth = 6;
            colMataikhoan.Name = "colMataikhoan";
            colMataikhoan.ReadOnly = true;
            // 
            // colTendangnhap
            // 
            colTendangnhap.DataPropertyName = "tendangnhap";
            colTendangnhap.FillWeight = 105F;
            colTendangnhap.HeaderText = "Tên đăng nhập";
            colTendangnhap.MinimumWidth = 6;
            colTendangnhap.Name = "colTendangnhap";
            colTendangnhap.ReadOnly = true;
            // 
            // colGmail
            // 
            colGmail.DataPropertyName = "gmail";
            colGmail.FillWeight = 120F;
            colGmail.HeaderText = "Gmail";
            colGmail.MinimumWidth = 6;
            colGmail.Name = "colGmail";
            colGmail.ReadOnly = true;
            // 
            // colMatkhau
            // 
            colMatkhau.DataPropertyName = "matkhau";
            colMatkhau.FillWeight = 95F;
            colMatkhau.HeaderText = "Mật khẩu";
            colMatkhau.MinimumWidth = 6;
            colMatkhau.Name = "colMatkhau";
            colMatkhau.ReadOnly = true;
            // 
            // colVaitro
            // 
            colVaitro.DataPropertyName = "vaitro";
            colVaitro.FillWeight = 70F;
            colVaitro.HeaderText = "Vai trò";
            colVaitro.MinimumWidth = 6;
            colVaitro.Name = "colVaitro";
            colVaitro.ReadOnly = true;
            // 
            // colNgaytao
            // 
            colNgaytao.DataPropertyName = "ngaytao";
            colNgaytao.FillWeight = 95F;
            colNgaytao.HeaderText = "Ngày tạo";
            colNgaytao.MinimumWidth = 6;
            colNgaytao.Name = "colNgaytao";
            colNgaytao.ReadOnly = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(228, 234, 242);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(tlpInputs);
            panel2.Controls.Add(flpDetailButtons);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(18, 510);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(18, 10, 18, 12);
            panel2.Size = new Size(1332, 305);
            panel2.TabIndex = 1;
            // 
            // tlpInputs
            // 
            tlpInputs.ColumnCount = 4;
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInputs.Controls.Add(label2, 0, 0);
            tlpInputs.Controls.Add(txtMataikhoan, 1, 0);
            tlpInputs.Controls.Add(label3, 0, 1);
            tlpInputs.Controls.Add(txtTendangnhap, 1, 1);
            tlpInputs.Controls.Add(lblGmail, 0, 2);
            tlpInputs.Controls.Add(txtGmail, 1, 2);
            tlpInputs.Controls.Add(label4, 0, 3);
            tlpInputs.Controls.Add(txtMatkhau, 1, 3);
            tlpInputs.Controls.Add(label6, 2, 0);
            tlpInputs.Controls.Add(cboVaitro, 3, 0);
            tlpInputs.Controls.Add(label7, 2, 1);
            tlpInputs.Controls.Add(txtNgaytao, 3, 1);
            tlpInputs.Controls.Add(pnlPasswordNotes, 2, 2);
            tlpInputs.Dock = DockStyle.Fill;
            tlpInputs.Location = new Point(18, 42);
            tlpInputs.Name = "tlpInputs";
            tlpInputs.RowCount = 4;
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpInputs.Size = new Size(1294, 201);
            tlpInputs.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 41, 59);
            label2.Location = new Point(3, 13);
            label2.Name = "label2";
            label2.Size = new Size(115, 23);
            label2.TabIndex = 0;
            label2.Text = "Mã tài khoản";
            // 
            // txtMataikhoan
            // 
            txtMataikhoan.BackColor = Color.FromArgb(241, 245, 249);
            txtMataikhoan.Dock = DockStyle.Fill;
            txtMataikhoan.Font = new Font("Segoe UI", 10F);
            txtMataikhoan.Location = new Point(138, 8);
            txtMataikhoan.Margin = new Padding(3, 8, 28, 8);
            txtMataikhoan.Name = "txtMataikhoan";
            txtMataikhoan.ReadOnly = true;
            txtMataikhoan.Size = new Size(496, 30);
            txtMataikhoan.TabIndex = 6;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(3, 63);
            label3.Name = "label3";
            label3.Size = new Size(128, 23);
            label3.TabIndex = 1;
            label3.Text = "Tên đăng nhập";
            // 
            // txtTendangnhap
            // 
            txtTendangnhap.Dock = DockStyle.Fill;
            txtTendangnhap.Font = new Font("Segoe UI", 10F);
            txtTendangnhap.Location = new Point(138, 58);
            txtTendangnhap.Margin = new Padding(3, 8, 28, 8);
            txtTendangnhap.Name = "txtTendangnhap";
            txtTendangnhap.Size = new Size(496, 30);
            txtTendangnhap.TabIndex = 8;
            txtTendangnhap.TextChanged += txtTendangnhap_TextChanged;
            // 
            // lblGmail
            // 
            lblGmail.Anchor = AnchorStyles.Left;
            lblGmail.AutoSize = true;
            lblGmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGmail.ForeColor = Color.FromArgb(30, 41, 59);
            lblGmail.Location = new Point(3, 113);
            lblGmail.Name = "lblGmail";
            lblGmail.Size = new Size(57, 23);
            lblGmail.TabIndex = 22;
            lblGmail.Text = "Gmail";
            // 
            // txtGmail
            // 
            txtGmail.Dock = DockStyle.Fill;
            txtGmail.Font = new Font("Segoe UI", 10F);
            txtGmail.Location = new Point(138, 108);
            txtGmail.Margin = new Padding(3, 8, 28, 8);
            txtGmail.Name = "txtGmail";
            txtGmail.PlaceholderText = "Ví dụ: nguyenvana@gmail.com";
            txtGmail.Size = new Size(496, 30);
            txtGmail.TabIndex = 9;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 41, 59);
            label4.Location = new Point(3, 164);
            label4.Name = "label4";
            label4.Size = new Size(86, 23);
            label4.TabIndex = 2;
            label4.Text = "Mật khẩu";
            // 
            // txtMatkhau
            // 
            txtMatkhau.Dock = DockStyle.Fill;
            txtMatkhau.Font = new Font("Segoe UI", 10F);
            txtMatkhau.Location = new Point(138, 158);
            txtMatkhau.Margin = new Padding(3, 8, 28, 8);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.Size = new Size(496, 30);
            txtMatkhau.TabIndex = 10;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(30, 41, 59);
            label6.Location = new Point(665, 13);
            label6.Name = "label6";
            label6.Size = new Size(63, 23);
            label6.TabIndex = 4;
            label6.Text = "Vai trò";
            // 
            // cboVaitro
            // 
            cboVaitro.Dock = DockStyle.Fill;
            cboVaitro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaitro.Font = new Font("Segoe UI", 10F);
            cboVaitro.FormattingEnabled = true;
            cboVaitro.Location = new Point(770, 8);
            cboVaitro.Margin = new Padding(3, 8, 3, 8);
            cboVaitro.Name = "cboVaitro";
            cboVaitro.Size = new Size(521, 31);
            cboVaitro.TabIndex = 12;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(30, 41, 59);
            label7.Location = new Point(665, 63);
            label7.Name = "label7";
            label7.Size = new Size(83, 23);
            label7.TabIndex = 5;
            label7.Text = "Ngày tạo";
            // 
            // txtNgaytao
            // 
            txtNgaytao.BackColor = Color.FromArgb(241, 245, 249);
            txtNgaytao.Dock = DockStyle.Fill;
            txtNgaytao.Font = new Font("Segoe UI", 10F);
            txtNgaytao.Location = new Point(770, 58);
            txtNgaytao.Margin = new Padding(3, 8, 3, 8);
            txtNgaytao.Name = "txtNgaytao";
            txtNgaytao.ReadOnly = true;
            txtNgaytao.Size = new Size(521, 30);
            txtNgaytao.TabIndex = 7;
            // 
            // pnlPasswordNotes
            // 
            tlpInputs.SetColumnSpan(pnlPasswordNotes, 2);
            pnlPasswordNotes.Controls.Add(label5);
            pnlPasswordNotes.Controls.Add(label10);
            pnlPasswordNotes.Controls.Add(label11);
            pnlPasswordNotes.Dock = DockStyle.Fill;
            pnlPasswordNotes.Location = new Point(665, 108);
            pnlPasswordNotes.Margin = new Padding(3, 8, 3, 4);
            pnlPasswordNotes.Name = "pnlPasswordNotes";
            tlpInputs.SetRowSpan(pnlPasswordNotes, 2);
            pnlPasswordNotes.Size = new Size(626, 89);
            pnlPasswordNotes.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label5.ForeColor = Color.FromArgb(71, 85, 105);
            label5.Location = new Point(0, 24);
            label5.Name = "label5";
            label5.Size = new Size(328, 20);
            label5.TabIndex = 22;
            label5.Text = "• Mật khẩu (≥ 8 ký tự, chữ hoa, số, ký tự đặc biệt).";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label10.ForeColor = Color.FromArgb(71, 85, 105);
            label10.Location = new Point(0, 4);
            label10.Name = "label10";
            label10.Size = new Size(331, 20);
            label10.TabIndex = 20;
            label10.Text = "• Khi tạo tài khoản cần nhập Gmail (@gmail.com)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label11.ForeColor = Color.FromArgb(71, 85, 105);
            label11.Location = new Point(0, 44);
            label11.Name = "label11";
            label11.Size = new Size(360, 20);
            label11.TabIndex = 21;
            label11.Text = "• Để trống mật khẩu khi sửa nếu không muốn thay đổi.";
            label11.Click += label11_Click;
            // 
            // flpDetailButtons
            // 
            flpDetailButtons.Controls.Add(BtnThoatTk);
            flpDetailButtons.Controls.Add(BtnLuuTk);
            flpDetailButtons.Controls.Add(BtnLamtrongTk);
            flpDetailButtons.Controls.Add(BTnXoaTk);
            flpDetailButtons.Controls.Add(BtnSuaTk);
            flpDetailButtons.Controls.Add(BtnThemTK);
            flpDetailButtons.Dock = DockStyle.Bottom;
            flpDetailButtons.FlowDirection = FlowDirection.RightToLeft;
            flpDetailButtons.Location = new Point(18, 243);
            flpDetailButtons.Name = "flpDetailButtons";
            flpDetailButtons.Padding = new Padding(0, 6, 0, 0);
            flpDetailButtons.Size = new Size(1294, 48);
            flpDetailButtons.TabIndex = 2;
            // 
            // BtnThoatTk
            // 
            BtnThoatTk.BackColor = Color.FromArgb(108, 122, 137);
            BtnThoatTk.Cursor = Cursors.Hand;
            BtnThoatTk.FlatAppearance.BorderSize = 0;
            BtnThoatTk.FlatStyle = FlatStyle.Flat;
            BtnThoatTk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnThoatTk.ForeColor = Color.White;
            BtnThoatTk.Location = new Point(1192, 6);
            BtnThoatTk.Margin = new Padding(10, 0, 0, 0);
            BtnThoatTk.Name = "BtnThoatTk";
            BtnThoatTk.Size = new Size(102, 36);
            BtnThoatTk.TabIndex = 18;
            BtnThoatTk.Text = "Hủy";
            BtnThoatTk.UseVisualStyleBackColor = false;
            BtnThoatTk.Click += BtnThoatTk_Click;
            // 
            // BtnLuuTk
            // 
            BtnLuuTk.BackColor = Color.FromArgb(37, 117, 212);
            BtnLuuTk.Cursor = Cursors.Hand;
            BtnLuuTk.FlatAppearance.BorderSize = 0;
            BtnLuuTk.FlatStyle = FlatStyle.Flat;
            BtnLuuTk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnLuuTk.ForeColor = Color.White;
            BtnLuuTk.Location = new Point(1080, 6);
            BtnLuuTk.Margin = new Padding(10, 0, 0, 0);
            BtnLuuTk.Name = "BtnLuuTk";
            BtnLuuTk.Size = new Size(102, 36);
            BtnLuuTk.TabIndex = 17;
            BtnLuuTk.Text = "Lưu";
            BtnLuuTk.UseVisualStyleBackColor = false;
            BtnLuuTk.Click += BtnLuuTk_Click;
            // 
            // BtnLamtrongTk
            // 
            BtnLamtrongTk.BackColor = Color.FromArgb(71, 85, 105);
            BtnLamtrongTk.Cursor = Cursors.Hand;
            BtnLamtrongTk.FlatAppearance.BorderSize = 0;
            BtnLamtrongTk.FlatStyle = FlatStyle.Flat;
            BtnLamtrongTk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnLamtrongTk.ForeColor = Color.White;
            BtnLamtrongTk.Location = new Point(940, 6);
            BtnLamtrongTk.Margin = new Padding(10, 0, 0, 0);
            BtnLamtrongTk.Name = "BtnLamtrongTk";
            BtnLamtrongTk.Size = new Size(130, 36);
            BtnLamtrongTk.TabIndex = 16;
            BtnLamtrongTk.Text = "🔄   Làm trống";
            BtnLamtrongTk.UseVisualStyleBackColor = false;
            BtnLamtrongTk.Click += BtnLamtrongTk_Click;
            // 
            // BTnXoaTk
            // 
            BTnXoaTk.BackColor = Color.FromArgb(20, 38, 60);
            BTnXoaTk.Cursor = Cursors.Hand;
            BTnXoaTk.FlatAppearance.BorderSize = 0;
            BTnXoaTk.FlatStyle = FlatStyle.Flat;
            BTnXoaTk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BTnXoaTk.ForeColor = Color.White;
            BTnXoaTk.Location = new Point(775, 6);
            BTnXoaTk.Margin = new Padding(10, 0, 0, 0);
            BTnXoaTk.Name = "BTnXoaTk";
            BTnXoaTk.Size = new Size(155, 36);
            BTnXoaTk.TabIndex = 15;
            BTnXoaTk.Text = "🗑   Xóa tài khoản";
            BTnXoaTk.UseVisualStyleBackColor = false;
            BTnXoaTk.Click += BTnXoaTk_Click;
            // 
            // BtnSuaTk
            // 
            BtnSuaTk.BackColor = Color.FromArgb(20, 38, 60);
            BtnSuaTk.Cursor = Cursors.Hand;
            BtnSuaTk.FlatAppearance.BorderSize = 0;
            BtnSuaTk.FlatStyle = FlatStyle.Flat;
            BtnSuaTk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnSuaTk.ForeColor = Color.White;
            BtnSuaTk.Location = new Point(610, 6);
            BtnSuaTk.Margin = new Padding(10, 0, 0, 0);
            BtnSuaTk.Name = "BtnSuaTk";
            BtnSuaTk.Size = new Size(155, 36);
            BtnSuaTk.TabIndex = 14;
            BtnSuaTk.Text = "📝   Sửa tài khoản";
            BtnSuaTk.UseVisualStyleBackColor = false;
            BtnSuaTk.Click += BtnSuaTk_Click;
            // 
            // BtnThemTK
            // 
            BtnThemTK.BackColor = Color.FromArgb(20, 38, 60);
            BtnThemTK.Cursor = Cursors.Hand;
            BtnThemTK.FlatAppearance.BorderSize = 0;
            BtnThemTK.FlatStyle = FlatStyle.Flat;
            BtnThemTK.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnThemTK.ForeColor = Color.White;
            BtnThemTK.Location = new Point(435, 6);
            BtnThemTK.Margin = new Padding(10, 0, 0, 0);
            BtnThemTK.Name = "BtnThemTK";
            BtnThemTK.Size = new Size(165, 36);
            BtnThemTK.TabIndex = 13;
            BtnThemTK.Text = "➕   Thêm tài khoản";
            BtnThemTK.UseVisualStyleBackColor = false;
            BtnThemTK.Click += BtnThemTK_Click;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(18, 10);
            label1.Name = "label1";
            label1.Size = new Size(1294, 32);
            label1.TabIndex = 0;
            label1.Text = "Thông tin tài khoản";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(20, 38, 60);
            panel5.Controls.Add(label9);
            panel5.Controls.Add(BtnExit);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(18, 14);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(12);
            panel5.Size = new Size(1332, 72);
            panel5.TabIndex = 5;
            // 
            // label9
            // 
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
            label9.ForeColor = Color.White;
            label9.Location = new Point(12, 12);
            label9.Name = "label9";
            label9.Size = new Size(1143, 48);
            label9.TabIndex = 4;
            label9.Text = "QUẢN LÝ TÀI KHOẢN ĐĂNG NHẬP";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            label9.Click += label9_Click;
            // 
            // BtnExit
            // 
            BtnExit.BackColor = Color.FromArgb(37, 117, 212);
            BtnExit.Cursor = Cursors.Hand;
            BtnExit.Dock = DockStyle.Right;
            BtnExit.FlatAppearance.BorderSize = 0;
            BtnExit.FlatStyle = FlatStyle.Flat;
            BtnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnExit.ForeColor = Color.White;
            BtnExit.Location = new Point(1155, 12);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(165, 48);
            BtnExit.TabIndex = 19;
            BtnExit.Text = "⬅ Quay lại CSVC";
            BtnExit.UseVisualStyleBackColor = false;
            BtnExit.Click += BtnExit_Click;
            // 
            // FrmTaikhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1368, 829);
            Controls.Add(pnlMain);
            MinimumSize = new Size(1020, 660);
            Name = "FrmTaikhoan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý tài khoản";
            Load += FrmTaikhoan_Load;
            pnlMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTaikhoan).EndInit();
            panel2.ResumeLayout(false);
            tlpInputs.ResumeLayout(false);
            tlpInputs.PerformLayout();
            pnlPasswordNotes.ResumeLayout(false);
            pnlPasswordNotes.PerformLayout();
            flpDetailButtons.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private void txtTendangnhap_TextChanged(object sender, EventArgs e)
        {
        }

        private Panel pnlMain;
        private TableLayoutPanel tlpInputs;
        private Panel pnlPasswordNotes;
        private FlowLayoutPanel flpDetailButtons;

        private Panel panel1;
        private Panel panel2;
        private DataGridView dgvTaikhoan;
        private TextBox txtMatkhau;
        private TextBox txtGmail;
        private TextBox txtTendangnhap;
        private TextBox txtNgaytao;
        private TextBox txtMataikhoan;
        private Label label7;
        private Label label6;
        private Label label4;
        private Label lblGmail;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cboVaitro;
        private Button BtnLamtrongTk;
        private Button BTnXoaTk;
        private Button BtnSuaTk;
        private Button BtnThemTK;
        private Button BtnThoatTk;
        private Button BtnLuuTk;
        private Label label9;
        private Panel panel5;
        private Button BtnExit;
        private Label label11;
        private Label label10;
        private DataGridViewTextBoxColumn colMataikhoan;
        private DataGridViewTextBoxColumn colTendangnhap;
        private DataGridViewTextBoxColumn colGmail;
        private DataGridViewTextBoxColumn colMatkhau;
        private DataGridViewTextBoxColumn colVaitro;
        private DataGridViewTextBoxColumn colNgaytao;
        private Label label5;
    }
}