using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    public partial class FrmDangnhap : Form
    {
        private object sqlDbType;

        public FrmDangnhap()
        {
            InitializeComponent();

        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string tendangnhap = txtTendangnhap.Text.Trim();
            string matkhau = txtMatkhau.Text.Trim();
            if (string.IsNullOrWhiteSpace(tendangnhap) || string.IsNullOrWhiteSpace(matkhau))
            {
                MessageBox.Show("Nhập đầy đủ tài khoản và mật khẩu");
                return;
            }
            string sql = @"select vaitro from taikhoan where tendangnhap =@tendangnhap and matkhau =@matkhau";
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
                        cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 100).Value = matkhau;
                        object ketqua = cmd.ExecuteScalar();
                        if (ketqua != null && ketqua != DBNull.Value)
                        {
                            string vaiTro = ketqua.ToString();

                            // Chỉ chấp nhận hai loại quyền hợp lệ
                            if (vaiTro != "Admin" && vaiTro != "User")
                            {
                                MessageBox.Show("Quyền tài khoản không hợp lệ!");
                                return;
                            }

                            MessageBox.Show("Đăng nhập thành công!");

                            // 3. Ẩn Form đăng nhập
                            this.Hide();

                            // 4. Mở Form chính và truyền quyền
                            using (Form1 f = new Form1(vaiTro, tendangnhap))
                            {
                                f.ShowDialog();
                            }

                            // 5. Khi Form chính đóng, hiện lại Form đăng nhập
                            this.Show();
                            txtMatkhau.Clear();
                            txtTendangnhap.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");

                            txtMatkhau.Clear();
                            txtMatkhau.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message);
            }
        }
        private bool dangHienMatKhau = false;
        private void FrmTaikhoan_Load(object sender, EventArgs e)
        {
            txtMatkhau.UseSystemPasswordChar = true;

            dangHienMatKhau = false;

            // Hiển thị icon mắt bị gạch
            ptceye.Visible = false;
            ptceye_off.Visible = true;

            ptceye.Cursor = Cursors.Hand;
            ptceye_off.Cursor = Cursors.Hand;
        }
        private void HienAnMatKhau()
        {
            dangHienMatKhau = !dangHienMatKhau;

            if (dangHienMatKhau)
            {
                // Hiện mật khẩu
                txtMatkhau.UseSystemPasswordChar = false;

                ptceye.Visible = true;
                ptceye_off.Visible = false;
            }
            else
            {
                // Ẩn mật khẩu
                txtMatkhau.UseSystemPasswordChar = true;

                ptceye.Visible = false;
                ptceye_off.Visible = true;
            }
        }
        private void btnThoatdangnhap_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtTendangnhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            HienAnMatKhau();
        }

        private void label4_Click(object sender, EventArgs e)
        {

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

        private void ptceye_Click(object sender, EventArgs e)
        {
            HienAnMatKhau();
        }

        private void lblBrandIcon_Click(object sender, EventArgs e)
        {

        }
        private string HienHopThoaiNhapGmail()
        {
            using (Form f = new Form())
            {
                f.Text = "Xác nhận Gmail khôi phục mật khẩu";
                f.Size = new Size(440, 220);
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.BackColor = Color.FromArgb(238, 242, 247);

                Label lbl = new Label()
                {
                    Text = "Nhập địa chỉ Gmail đã đăng ký với tài khoản:",
                    Location = new Point(24, 22),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59)
                };

                TextBox txt = new TextBox()
                {
                    Location = new Point(24, 54),
                    Size = new Size(375, 32),
                    Font = new Font("Segoe UI", 10.5F),
                    PlaceholderText = "Ví dụ: nguyenvana@gmail.com"
                };

                Button btnXacNhan = new Button()
                {
                    Text = "Xác nhận",
                    DialogResult = DialogResult.OK,
                    Location = new Point(185, 108),
                    Size = new Size(105, 38),
                    BackColor = Color.FromArgb(37, 117, 212),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnXacNhan.FlatAppearance.BorderSize = 0;

                Button btnHuy = new Button()
                {
                    Text = "Hủy",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(298, 108),
                    Size = new Size(101, 38),
                    BackColor = Color.FromArgb(108, 122, 137),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnHuy.FlatAppearance.BorderSize = 0;

                f.Controls.AddRange(new Control[] { lbl, txt, btnXacNhan, btnHuy });
                f.AcceptButton = btnXacNhan;
                f.CancelButton = btnHuy;

                return f.ShowDialog(this) == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }

        private void lnkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string gmail = HienHopThoaiNhapGmail();
            if (gmail == null) return;

            if (string.IsNullOrWhiteSpace(gmail))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Gmail!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, VaiTro
                FROM TaiKhoan
                WHERE LOWER(LTRIM(RTRIM(Gmail))) = LOWER(@Gmail)";

                    string maTK = "", tenDangNhap = "", vaiTro = "";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100).Value = gmail;
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read())
                            {
                                MessageBox.Show("Gmail không tồn tại hoặc chưa được liên kết với tài khoản nào!",
                                    "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            maTK = rd["MaTaiKhoan"].ToString();
                            tenDangNhap = rd["TenDangNhap"].ToString();
                            vaiTro = rd["VaiTro"].ToString();
                        }
                    }

                    if (vaiTro == "Admin")
                    {
                        MessageBox.Show("Xác nhận Gmail Admin thành công! Hệ thống sẽ mở Quản lý tài khoản để bạn đặt lại mật khẩu.",
                            "Xác thực thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();
                        using (FrmTaikhoan f = new FrmTaikhoan("Admin", tenDangNhap))
                        {
                            f.ShowDialog();
                        }
                        this.Show();
                    }
                    else
                    {
                        // Kiểm tra xem User đã gửi yêu cầu trước đó chưa được duyệt hay chưa
                        string sqlCheck = @"
                    SELECT COUNT(*) FROM YeuCauQuenMatKhau
                    WHERE MaTaiKhoan = @MaTK AND TrangThai = N'Chờ duyệt'";

                        using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                        {
                            cmdCheck.Parameters.Add("@MaTK", SqlDbType.VarChar, 10).Value = maTK;
                            if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Tài khoản của bạn đã gửi yêu cầu trước đó và đang chờ Admin phê duyệt!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }

                        // Gửi thông báo yêu cầu tới Admin
                        string sqlInsert = @"
                    INSERT INTO YeuCauQuenMatKhau (MaTaiKhoan, TenDangNhap, Gmail, TrangThai)
                    VALUES (@MaTK, @TenDangNhap, @Gmail, N'Chờ duyệt')";

                        using (SqlCommand cmdIns = new SqlCommand(sqlInsert, conn))
                        {
                            cmdIns.Parameters.Add("@MaTK", SqlDbType.VarChar, 10).Value = maTK;
                            cmdIns.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50).Value = tenDangNhap;
                            cmdIns.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100).Value = gmail;
                            cmdIns.ExecuteNonQuery();
                        }

                        MessageBox.Show(
                            "Đã gửi thông báo yêu cầu cấp lại mật khẩu tới Admin!\nVui lòng liên hệ hoặc chờ Admin phê duyệt.",
                            "Đã gửi yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xử lý quên mật khẩu: " + ex.Message);
            }
        }
    }
}
