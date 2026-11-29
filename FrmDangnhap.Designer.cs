using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    partial class FrmDangnhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDangnhap));
            pnlLeft = new Panel();
            lblBrandIcon = new Label();
            label4 = new Label();
            pnlDivider = new Panel();
            lblSubBrand = new Label();
            pnlRight = new Panel();
            label3 = new Label();
            lblSubtitle = new Label();
            label1 = new Label();
            pnlUserBox = new Panel();
            txtTendangnhap = new TextBox();
            label2 = new Label();
            pnlPassBox = new Panel();
            txtMatkhau = new TextBox();
            ptceye = new PictureBox();
            ptceye_off = new PictureBox();
            btnDangnhap = new Button();
            btnThoatdangnhap = new Button();
            lnkQuenMatKhau = new LinkLabel();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlUserBox.SuspendLayout();
            pnlPassBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ptceye).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptceye_off).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(20, 38, 60);
            pnlLeft.Controls.Add(lblBrandIcon);
            pnlLeft.Controls.Add(label4);
            pnlLeft.Controls.Add(pnlDivider);
            pnlLeft.Controls.Add(lblSubBrand);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(330, 490);
            pnlLeft.TabIndex = 0;
            // 
            // lblBrandIcon
            // 
            lblBrandIcon.Font = new Font("Segoe UI Emoji", 38F);
            lblBrandIcon.ForeColor = Color.White;
            lblBrandIcon.Location = new Point(20, 95);
            lblBrandIcon.Name = "lblBrandIcon";
            lblBrandIcon.Size = new Size(290, 75);
            lblBrandIcon.TabIndex = 0;
            lblBrandIcon.Text = "🏫";
            lblBrandIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblBrandIcon.Click += lblBrandIcon_Click;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(20, 180);
            label4.Name = "label4";
            label4.Size = new Size(290, 64);
            label4.TabIndex = 1;
            label4.Text = "QUẢN LÝ CƠ SỞ VẬT CHẤT\r\nNHÀ TRƯỜNG";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(37, 117, 212);
            pnlDivider.Location = new Point(125, 258);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(80, 3);
            pnlDivider.TabIndex = 2;
            // 
            // lblSubBrand
            // 
            lblSubBrand.Font = new Font("Segoe UI", 9.8F);
            lblSubBrand.ForeColor = Color.FromArgb(180, 198, 220);
            lblSubBrand.Location = new Point(24, 276);
            lblSubBrand.Name = "lblSubBrand";
            lblSubBrand.Size = new Size(282, 54);
            lblSubBrand.TabIndex = 3;
            lblSubBrand.Text = "Hệ thống theo dõi phòng học,\r\nthiết bị và tình trạng sử dụng";
            lblSubBrand.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(238, 242, 247);
            pnlRight.Controls.Add(label3);
            pnlRight.Controls.Add(lblSubtitle);
            pnlRight.Controls.Add(label1);
            pnlRight.Controls.Add(pnlUserBox);
            pnlRight.Controls.Add(label2);
            pnlRight.Controls.Add(pnlPassBox);
            pnlRight.Controls.Add(btnDangnhap);
            pnlRight.Controls.Add(btnThoatdangnhap);
            pnlRight.Controls.Add(lnkQuenMatKhau);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(330, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(530, 490);
            pnlRight.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(20, 38, 60);
            label3.Location = new Point(48, 48);
            label3.Name = "label3";
            label3.Size = new Size(364, 41);
            label3.TabIndex = 0;
            label3.Text = "ĐĂNG NHẬP HỆ THỐNG";
            label3.Click += label3_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.8F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(50, 92);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(356, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Vui lòng nhập tài khoản được cấp để tiếp tục";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(50, 140);
            label1.Name = "label1";
            label1.Size = new Size(138, 25);
            label1.TabIndex = 2;
            label1.Text = "Tên đăng nhập";
            // 
            // pnlUserBox
            // 
            pnlUserBox.BackColor = Color.White;
            pnlUserBox.BorderStyle = BorderStyle.FixedSingle;
            pnlUserBox.Controls.Add(txtTendangnhap);
            pnlUserBox.Location = new Point(50, 168);
            pnlUserBox.Name = "pnlUserBox";
            pnlUserBox.Padding = new Padding(12, 8, 12, 6);
            pnlUserBox.Size = new Size(430, 42);
            pnlUserBox.TabIndex = 3;
            // 
            // txtTendangnhap
            // 
            txtTendangnhap.BackColor = Color.White;
            txtTendangnhap.BorderStyle = BorderStyle.None;
            txtTendangnhap.Dock = DockStyle.Fill;
            txtTendangnhap.Font = new Font("Segoe UI", 11F);
            txtTendangnhap.ForeColor = Color.FromArgb(15, 23, 42);
            txtTendangnhap.Location = new Point(12, 8);
            txtTendangnhap.Name = "txtTendangnhap";
            txtTendangnhap.PlaceholderText = "Nhập tên tài khoản...";
            txtTendangnhap.Size = new Size(404, 25);
            txtTendangnhap.TabIndex = 0;
            txtTendangnhap.TextChanged += txtTendangnhap_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 41, 59);
            label2.Location = new Point(50, 230);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 4;
            label2.Text = "Mật khẩu";
            // 
            // pnlPassBox
            // 
            pnlPassBox.BackColor = Color.White;
            pnlPassBox.BorderStyle = BorderStyle.FixedSingle;
            pnlPassBox.Controls.Add(txtMatkhau);
            pnlPassBox.Controls.Add(ptceye);
            pnlPassBox.Controls.Add(ptceye_off);
            pnlPassBox.Location = new Point(50, 258);
            pnlPassBox.Name = "pnlPassBox";
            pnlPassBox.Padding = new Padding(12, 8, 8, 6);
            pnlPassBox.Size = new Size(430, 42);
            pnlPassBox.TabIndex = 5;
            // 
            // txtMatkhau
            // 
            txtMatkhau.BackColor = Color.White;
            txtMatkhau.BorderStyle = BorderStyle.None;
            txtMatkhau.Dock = DockStyle.Fill;
            txtMatkhau.Font = new Font("Segoe UI", 11F);
            txtMatkhau.ForeColor = Color.FromArgb(15, 23, 42);
            txtMatkhau.Location = new Point(12, 8);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.PlaceholderText = "Nhập mật khẩu...";
            txtMatkhau.Size = new Size(344, 25);
            txtMatkhau.TabIndex = 0;
            txtMatkhau.UseSystemPasswordChar = true;
            // 
            // ptceye
            // 
            ptceye.BackColor = Color.White;
            ptceye.Cursor = Cursors.Hand;
            ptceye.Dock = DockStyle.Right;
            ptceye.ErrorImage = null;
            ptceye.Image = (Image)resources.GetObject("ptceye.Image");
            ptceye.InitialImage = null;
            ptceye.Location = new Point(356, 8);
            ptceye.Name = "ptceye";
            ptceye.Size = new Size(32, 26);
            ptceye.SizeMode = PictureBoxSizeMode.Zoom;
            ptceye.TabIndex = 1;
            ptceye.TabStop = false;
            ptceye.Visible = false;
            ptceye.Click += ptceye_Click;
            // 
            // ptceye_off
            // 
            ptceye_off.BackColor = Color.White;
            ptceye_off.Cursor = Cursors.Hand;
            ptceye_off.Dock = DockStyle.Right;
            ptceye_off.ErrorImage = null;
            ptceye_off.Image = (Image)resources.GetObject("ptceye_off.Image");
            ptceye_off.InitialImage = null;
            ptceye_off.Location = new Point(388, 8);
            ptceye_off.Name = "ptceye_off";
            ptceye_off.Size = new Size(32, 26);
            ptceye_off.SizeMode = PictureBoxSizeMode.Zoom;
            ptceye_off.TabIndex = 2;
            ptceye_off.TabStop = false;
            ptceye_off.Click += pictureBox1_Click;
            // 
            // btnDangnhap
            // 
            btnDangnhap.BackColor = Color.FromArgb(37, 117, 212);
            btnDangnhap.Cursor = Cursors.Hand;
            btnDangnhap.FlatAppearance.BorderSize = 0;
            btnDangnhap.FlatStyle = FlatStyle.Flat;
            btnDangnhap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDangnhap.ForeColor = Color.White;
            btnDangnhap.Location = new Point(50, 336);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(270, 46);
            btnDangnhap.TabIndex = 6;
            btnDangnhap.Text = "Đăng nhập";
            btnDangnhap.UseVisualStyleBackColor = false;
            btnDangnhap.Click += btnDangnhap_Click;
            // 
            // btnThoatdangnhap
            // 
            btnThoatdangnhap.BackColor = Color.FromArgb(108, 122, 137);
            btnThoatdangnhap.Cursor = Cursors.Hand;
            btnThoatdangnhap.FlatAppearance.BorderSize = 0;
            btnThoatdangnhap.FlatStyle = FlatStyle.Flat;
            btnThoatdangnhap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThoatdangnhap.ForeColor = Color.White;
            btnThoatdangnhap.Location = new Point(332, 336);
            btnThoatdangnhap.Name = "btnThoatdangnhap";
            btnThoatdangnhap.Size = new Size(148, 46);
            btnThoatdangnhap.TabIndex = 7;
            btnThoatdangnhap.Text = "Thoát";
            btnThoatdangnhap.UseVisualStyleBackColor = false;
            btnThoatdangnhap.Click += btnThoatdangnhap_Click;
            // 
            // lnkQuenMatKhau
            // 
            lnkQuenMatKhau.AutoSize = true;
            lnkQuenMatKhau.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            lnkQuenMatKhau.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkQuenMatKhau.LinkColor = Color.FromArgb(37, 117, 212);
            lnkQuenMatKhau.Location = new Point(352, 306);
            lnkQuenMatKhau.Name = "lnkQuenMatKhau";
            lnkQuenMatKhau.Size = new Size(140, 23);
            lnkQuenMatKhau.TabIndex = 8;
            lnkQuenMatKhau.TabStop = true;
            lnkQuenMatKhau.Text = "Quên mật khẩu?";
            lnkQuenMatKhau.LinkClicked += lnkQuenMatKhau_LinkClicked;
            // 
            // FrmDangnhap
            // 
            AcceptButton = btnDangnhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 490);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmDangnhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Hệ thống Quản lý Cơ sở Vật chất";
            Load += FrmDangnhap_Load;
            pnlLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlUserBox.ResumeLayout(false);
            pnlUserBox.PerformLayout();
            pnlPassBox.ResumeLayout(false);
            pnlPassBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ptceye).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptceye_off).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label lblBrandIcon;
        private Panel pnlDivider;
        private Label lblSubBrand;
        private Panel pnlRight;
        private Label lblSubtitle;
        private Panel pnlUserBox;
        private Panel pnlPassBox;

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtTendangnhap;
        private TextBox txtMatkhau;
        private Button btnDangnhap;
        private Button btnThoatdangnhap;
        private Label label4;
        private PictureBox ptceye_off;
        private PictureBox ptceye;
        private LinkLabel lnkQuenMatKhau;
    }
}