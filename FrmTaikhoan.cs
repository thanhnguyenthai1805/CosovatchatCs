using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace QuanLyCoSoVatChat
{
    public partial class FrmTaikhoan : Form
    {
        private string vaiTroDangNhap;
        private int trangThai = 0;
        private string maChon = "";
        private string tendangnhaptk;

        public FrmTaikhoan(String vaitro, string tendangnhap)
        {
            InitializeComponent();
            vaiTroDangNhap = vaitro;
            if (vaiTroDangNhap != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập");
                this.Load += (s, e) => this.Close();
                return;
            }
            tendangnhaptk = tendangnhap;
            cboVaitro.Items.Clear();
            cboVaitro.Items.Add("Admin");
            cboVaitro.Items.Add("User");
            cboVaitro.DropDownStyle = ComboBoxStyle.DropDownList;

            txtMataikhoan.ReadOnly = true;
            txtNgaytao.ReadOnly = true;

            txtMataikhoan.UseSystemPasswordChar = false;
            txtMatkhau.UseSystemPasswordChar = false;

            dgvTaikhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaikhoan.MultiSelect = false;
            dgvTaikhoan.ReadOnly = true;
            dgvTaikhoan.AllowUserToAddRows = false;

            loadTaikhoan();
            lamTrong();
            onOff(true);
        }

        private bool KiemTraMatKhau(string matKhau)
        {
            // Ít nhất 8 ký tự
            if (matKhau.Length < 8)
                return false;

            // Có ít nhất 1 chữ hoa
            if (!Regex.IsMatch(matKhau, "[A-Z]"))
                return false;

            // Có ít nhất 1 chữ số
            if (!Regex.IsMatch(matKhau, "[0-9]"))
                return false;

            // Có ít nhất 1 ký tự đặc biệt
            if (!Regex.IsMatch(matKhau, @"[^a-zA-Z0-9\s]"))
                return false;

            return true;
        }

        private bool KiemTraGmail(string gmail)
        {
            if (string.IsNullOrWhiteSpace(gmail))
                return false;

            return Regex.IsMatch(gmail, @"^[a-zA-Z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase);
        }

        private string TaoMaTaiKhoan(SqlConnection conn)
        {
            int so = 1;

            while (true)
            {
                string ma = "TK" + so.ToString("D3");

                string sql = @"
                    SELECT COUNT(*)
                    FROM TaiKhoan
                    WHERE MaTaiKhoan = @MaTaiKhoan";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10)
                        .Value = ma;

                    int tonTai = Convert.ToInt32(cmd.ExecuteScalar());

                    if (tonTai == 0)
                    {
                        return ma;
                    }
                }

                so++;
            }
        }

        private void loadTaikhoan()
        {
            string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, Gmail, MatKhau, VaiTro, NgayTao
                FROM TaiKhoan
                ORDER BY MaTaiKhoan ASC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvTaikhoan.AutoGenerateColumns = false;
                        dgvTaikhoan.DataSource = dt;
                    }
                }

                dgvTaikhoan.Columns["colNgayTao"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                dgvTaikhoan.ClearSelection();
                dgvTaikhoan.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tài khoản: " + ex.Message);
            }
        }

        private void onOff(Boolean a)
        {
            BtnThemTK.Enabled = a;
            BtnSuaTk.Enabled = a;
            BTnXoaTk.Enabled = a;
            BtnLamtrongTk.Enabled = a;

            BtnLuuTk.Enabled = !a;
            BtnThoatTk.Enabled = !a;

            txtTendangnhap.ReadOnly = a;
            txtGmail.ReadOnly = a;
            txtMatkhau.ReadOnly = a;
            cboVaitro.Enabled = !a;

            txtMataikhoan.ReadOnly = true;
            txtNgaytao.ReadOnly = true;
        }

        private void lamTrong()
        {
            txtMataikhoan.Clear();
            txtTendangnhap.Clear();
            txtGmail.Clear();
            txtMatkhau.Clear();
            txtNgaytao.Clear();

            cboVaitro.SelectedIndex = -1;

            maChon = "";

            dgvTaikhoan.ClearSelection();
            dgvTaikhoan.CurrentCell = null;
        }

        private void FrmTaikhoan_Load(object sender, EventArgs e)
        {
        }

        private void dgvTaikhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvTaikhoan_CellClick(sender, e);
        }

        private void BtnThemTK_Click(object sender, EventArgs e)
        {
            lamTrong();
            trangThai = 1;
            onOff(false);
            txtTendangnhap.Focus();
        }

        private void BtnSuaTk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maChon))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            trangThai = -1;
            onOff(false);
            txtTendangnhap.Focus();
        }

        private void BTnXoaTk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maChon))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            if (txtTendangnhap.Text == tendangnhaptk)
            {
                MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tài khoản này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sql = @"
                        DELETE FROM TaiKhoan
                        WHERE MaTaiKhoan = @MaTaiKhoan";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10)
                            .Value = maChon;

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show("Xóa tài khoản thành công!");
                            loadTaikhoan();
                            lamTrong();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message);
            }
        }

        private void BtnLuuTk_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTendangnhap.Text.Trim();
            string gmail = txtGmail.Text.Trim();
            string matKhau = txtMatkhau.Text;
            string vaiTro = cboVaitro.Text;

            if (trangThai != 1 && trangThai != -1)
            {
                MessageBox.Show("Vui lòng nhấn Thêm hoặc Sửa trước!");
                return;
            }

            // Kiểm tra tên đăng nhập
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                txtTendangnhap.Focus();
                return;
            }

            // Kiểm tra Gmail (bắt buộc khi thêm mới, hoặc kiểm tra định dạng nếu có nhập khi sửa)
            if (trangThai == 1 && string.IsNullOrWhiteSpace(gmail))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Gmail khi tạo tài khoản!");
                txtGmail.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(gmail) && !KiemTraGmail(gmail))
            {
                MessageBox.Show(
                    "Gmail không hợp lệ!\nVui lòng nhập đúng định dạng @gmail.com (ví dụ: ten@gmail.com).",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtGmail.Focus();
                return;
            }

            // Kiểm tra mật khẩu khi thêm mới
            if (trangThai == 1 && string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtMatkhau.Focus();
                return;
            }

            if ((trangThai == 1 || !string.IsNullOrWhiteSpace(matKhau)) && !KiemTraMatKhau(matKhau))
            {
                MessageBox.Show(
                    "Mật khẩu không hợp lệ!\n\n" +
                    "- Tối thiểu 8 ký tự.\n" +
                    "- Có ít nhất 1 chữ hoa.\n" +
                    "- Có ít nhất 1 chữ số.\n" +
                    "- Có ít nhất 1 ký tự đặc biệt.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtMatkhau.Focus();
                return;
            }

            if (cboVaitro.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn vai trò!");
                cboVaitro.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sql;

                    if (trangThai == 1)
                    {
                        sql = @"
                            INSERT INTO TaiKhoan
                            (MaTaiKhoan, TenDangNhap, Gmail, MatKhau, VaiTro)
                            VALUES
                            (@MaTaiKhoan, @TenDangNhap, @Gmail, @MatKhau, @VaiTro)";
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(matKhau))
                        {
                            sql = @"
                                UPDATE TaiKhoan
                                SET TenDangNhap = @TenDangNhap,
                                    Gmail = @Gmail,
                                    VaiTro = @VaiTro
                                WHERE MaTaiKhoan = @MaTaiKhoan";
                        }
                        else
                        {
                            sql = @"
                                UPDATE TaiKhoan
                                SET TenDangNhap = @TenDangNhap,
                                    Gmail = @Gmail,
                                    MatKhau = @MatKhau,
                                    VaiTro = @VaiTro
                                WHERE MaTaiKhoan = @MaTaiKhoan";
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50)
                            .Value = tenDangNhap;

                        cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100)
                            .Value = string.IsNullOrWhiteSpace(gmail) ? (object)DBNull.Value : gmail;

                        cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                            .Value = vaiTro;

                        if (trangThai == 1 || !string.IsNullOrWhiteSpace(matKhau))
                        {
                            cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 255)
                                .Value = matKhau;
                        }

                        if (trangThai == 1)
                        {
                            string maMoi = TaoMaTaiKhoan(conn);
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10)
                                .Value = maMoi;
                        }
                        else if (trangThai == -1)
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10)
                                .Value = maChon;
                        }

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show(
                                trangThai == 1
                                ? "Thêm tài khoản thành công!"
                                : "Cập nhật tài khoản thành công!");

                            trangThai = 0;

                            loadTaikhoan();
                            lamTrong();
                            onOff(true);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản cần cập nhật!");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    if (ex.Message.Contains("UX_TaiKhoan_Gmail") || ex.Message.Contains("Gmail"))
                        MessageBox.Show("Gmail này đã được sử dụng cho tài khoản khác!");
                    else
                        MessageBox.Show("Tên đăng nhập đã tồn tại!");
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu tài khoản: " + ex.Message);
            }
        }

        private void BtnLamtrongTk_Click(object sender, EventArgs e)
        {
            lamTrong();
            trangThai = 0;
            onOff(true);
        }

        private void BtnThoatTk_Click(object sender, EventArgs e)
        {
            lamTrong();
            trangThai = 0;
            onOff(true);
        }

        private void dgvTaikhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTaikhoan.Rows[e.RowIndex];
            maChon = row.Cells["colMaTaiKhoan"].Value?.ToString() ?? "";

            txtMataikhoan.Text =
                row.Cells["colMaTaiKhoan"].Value?.ToString() ?? "";

            txtTendangnhap.Text =
                row.Cells["colTenDangNhap"].Value?.ToString() ?? "";

            txtGmail.Text =
                row.Cells["colGmail"].Value?.ToString() ?? "";

            txtMatkhau.Text =
                row.Cells["colMatKhau"].Value?.ToString() ?? "";

            cboVaitro.Text =
                row.Cells["colVaiTro"].Value?.ToString() ?? "";

            if (row.Cells["colNgayTao"].Value != null &&
                row.Cells["colNgayTao"].Value != DBNull.Value)
            {
                txtNgaytao.Text = Convert.ToDateTime(
                    row.Cells["colNgayTao"].Value
                ).ToString("dd/MM/yyyy HH:mm");
            }
            else
            {
                txtNgaytao.Clear();
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}