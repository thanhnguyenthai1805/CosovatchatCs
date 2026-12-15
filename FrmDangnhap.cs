using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    public partial class FrmDangnhap : Form
    {
        private bool dangHienMatKhau = false;

        public FrmDangnhap()
        {
            InitializeComponent();
        }

        private void FrmDangnhap_Load(object sender, EventArgs e)
        {
            txtMatkhau.UseSystemPasswordChar = true;
            dangHienMatKhau = false;

            ptceye.Visible = false;
            ptceye_off.Visible = true;

            ptceye.Cursor = Cursors.Hand;
            ptceye_off.Cursor = Cursors.Hand;
            txtTendangnhap.Focus();
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string tendangnhap = txtTendangnhap.Text.Trim();
            string matkhau = txtMatkhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(tendangnhap) || string.IsNullOrWhiteSpace(matkhau))
            {
                MessageBox.Show("Nhập đầy đủ tài khoản và mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = @"SELECT VaiTro FROM TaiKhoan WHERE TenDangNhap = @tendangnhap AND MatKhau = @matkhau";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@tendangnhap", SqlDbType.NVarChar, 50).Value = tendangnhap;
                        cmd.Parameters.Add("@matkhau", SqlDbType.NVarChar, 100).Value = matkhau;

                        object ketqua = cmd.ExecuteScalar();
                        if (ketqua != null && ketqua != DBNull.Value)
                        {
                            string vaiTro = ketqua.ToString();

                            if (vaiTro != "Admin" && vaiTro != "User")
                            {
                                MessageBox.Show("Quyền tài khoản không hợp lệ!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.Hide();

                            using (var frm = new FrmAdmin(vaiTro, tendangnhap))
                            {
                                frm.ShowDialog();
                            }
                            this.Show();
                            txtMatkhau.Clear();
                            txtTendangnhap.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Đăng nhập thất bại",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtMatkhau.Clear();
                            txtMatkhau.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienAnMatKhau()
        {
            dangHienMatKhau = !dangHienMatKhau;

            if (dangHienMatKhau)
            {
                txtMatkhau.UseSystemPasswordChar = false;
                ptceye.Visible = true;
                ptceye_off.Visible = false;
            }
            else
            {
                txtMatkhau.UseSystemPasswordChar = true;
                ptceye.Visible = false;
                ptceye_off.Visible = true;
            }
        }

        private void btnThoatdangnhap_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            HienAnMatKhau();
        }

        private void ptceye_Click(object sender, EventArgs e)
        {
            HienAnMatKhau();
        }

        private void lnkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string tenDangNhapMacDinh = txtTendangnhap.Text.Trim();

            using (Form frm = new Form())
            {
                frm.Text = "Quên mật khẩu";
                frm.Size = new Size(400, 225);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.MaximizeBox = false;
                frm.MinimizeBox = false;
                frm.BackColor = Color.FromArgb(238, 242, 247);

                Label lblUser = new Label
                {
                    Text = "Tên đăng nhập:",
                    Left = 22,
                    Top = 24,
                    Width = 115,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };
                TextBox txtUser = new TextBox
                {
                    Left = 140,
                    Top = 21,
                    Width = 220,
                    Font = new Font("Segoe UI", 10F),
                    Text = tenDangNhapMacDinh
                };

                Label lblMail = new Label
                {
                    Text = "Gmail đã đăng ký:",
                    Left = 22,
                    Top = 66,
                    Width = 115,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };
                TextBox txtMail = new TextBox
                {
                    Left = 140,
                    Top = 63,
                    Width = 220,
                    Font = new Font("Segoe UI", 10F),
                    PlaceholderText = "Ví dụ: user@gmail.com"
                };

                Button btnGui = new Button
                {
                    Text = "Gửi yêu cầu",
                    Left = 140,
                    Top = 115,
                    Width = 110,
                    Height = 35,
                    BackColor = Color.FromArgb(37, 117, 212),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };
                btnGui.FlatAppearance.BorderSize = 0;

                Button btnHuy = new Button
                {
                    Text = "Hủy",
                    Left = 258,
                    Top = 115,
                    Width = 102,
                    Height = 35,
                    BackColor = Color.FromArgb(108, 122, 137),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel
                };
                btnHuy.FlatAppearance.BorderSize = 0;

                frm.Controls.AddRange(new Control[] { lblUser, txtUser, lblMail, txtMail, btnGui, btnHuy });
                frm.AcceptButton = btnGui;
                frm.CancelButton = btnHuy;

                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    GuiYeuCauQuenMatKhau(txtUser.Text, txtMail.Text);
                }
            }
        }

        private void GuiYeuCauQuenMatKhau(string tenDangNhap, string gmail)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(gmail))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Gmail đã đăng ký!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sqlTimTK = @"
                        SELECT MaTaiKhoan 
                        FROM TaiKhoan 
                        WHERE TenDangNhap = @TenDN AND LOWER(Gmail) = LOWER(@Gmail)";

                    string maTK = "";
                    using (SqlCommand cmd = new SqlCommand(sqlTimTK, conn))
                    {
                        cmd.Parameters.Add("@TenDN", SqlDbType.NVarChar, 50).Value = tenDangNhap.Trim();
                        cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100).Value = gmail.Trim();

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read())
                            {
                                MessageBox.Show(
                                    "Tên đăng nhập hoặc Gmail không khớp với dữ liệu hệ thống!\nVui lòng kiểm tra lại hoặc liên hệ Admin.",
                                    "Không tìm thấy tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            maTK = rd["MaTaiKhoan"].ToString();
                        }
                    }

                    string sqlCheckTrung = @"
                        SELECT COUNT(*) 
                        FROM YeuCauQuenMatKhau 
                        WHERE MaTaiKhoan = @MaTK AND TrangThai = N'Chờ duyệt'";

                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheckTrung, conn))
                    {
                        cmdCheck.Parameters.Add("@MaTK", SqlDbType.VarChar, 10).Value = maTK;
                        int dangCho = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (dangCho > 0)
                        {
                            MessageBox.Show(
                                "Tài khoản này đã gửi yêu cầu cấp lại mật khẩu trước đó và đang chờ Admin phê duyệt.\nVui lòng kiểm tra Gmail hoặc liên hệ Admin!",
                                "Yêu cầu đang chờ xử lý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    string sqlInsert = @"
                        INSERT INTO YeuCauQuenMatKhau (MaTaiKhoan, TenDangNhap, Gmail, NgayYeuCau, TrangThai)
                        VALUES (@MaTK, @TenDN, @Gmail, GETDATE(), N'Chờ duyệt')";

                    using (SqlCommand cmdIns = new SqlCommand(sqlInsert, conn))
                    {
                        cmdIns.Parameters.Add("@MaTK", SqlDbType.VarChar, 10).Value = maTK;
                        cmdIns.Parameters.Add("@TenDN", SqlDbType.NVarChar, 50).Value = tenDangNhap.Trim();
                        cmdIns.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100).Value = gmail.Trim();
                        cmdIns.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Đã gửi yêu cầu cấp lại mật khẩu thành công!\n" +
                        "Admin sẽ kiểm tra và gửi mật khẩu mới qua Gmail của bạn trong thời gian sớm nhất.",
                        "Gửi yêu cầu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi yêu cầu quên mật khẩu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Giữ lại các sự kiện trống để tránh lỗi nếu Designer vẫn đang trỏ tới
        private void FrmTaikhoan_Load(object sender, EventArgs e) { }
        private void txtTendangnhap_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void lblBrandIcon_Click(object sender, EventArgs e) { }
    }
}