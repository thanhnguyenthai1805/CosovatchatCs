using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace QuanLyCoSoVatChat
{
    public partial class FrmTaikhoan : Form
    {
        #region 1. Khai báo biến & Khởi tạo

        private int cheDoNhap = 0; // 0: Xem | 1: Thêm mới | -1: Sửa
        private string maTaiKhoanChon = "";
        private readonly string vaiTroDangNhap;
        private readonly string tenDangNhapHienTai;

        public FrmTaikhoan(string vaitro, string tendangnhap)
        {
            InitializeComponent();

            vaiTroDangNhap = vaitro;
            tenDangNhapHienTai = tendangnhap;

            if (vaiTroDangNhap != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
                this.Load += (s, e) => this.Close();
                return;
            }

            CauHinhBanDau();
            LoadDanhSachTaiKhoan();
            DatLaiTrangThaiXem();
        }

        private void CauHinhBanDau()
        {
            cboVaitro.Items.Clear();
            cboVaitro.Items.AddRange(new object[] { "Admin", "User" });
            cboVaitro.DropDownStyle = ComboBoxStyle.DropDownList;

            txtMataikhoan.ReadOnly = true;
            txtNgaytao.ReadOnly = true;
            txtMataikhoan.UseSystemPasswordChar = false;
            txtMatkhau.UseSystemPasswordChar = false;

            dgvTaikhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaikhoan.MultiSelect = false;
            dgvTaikhoan.ReadOnly = true;
            dgvTaikhoan.AllowUserToAddRows = false;
        }

        #endregion

        #region 2. Chế độ nhúng vào FrmAdmin

        public void CheDoNhung(Action khiQuayLai)
        {
            // 1. Ẩn sidebar trái của form con
            pnlSidebar.Visible = false;

            // 2. Đưa 4 nút chức năng xuống thanh nút flpDetailButtons (bên cạnh Lưu, Hủy)
            flpDetailButtons.Controls.Add(BtnLamtrongTk);
            flpDetailButtons.Controls.Add(BTnXoaTk);
            flpDetailButtons.Controls.Add(BtnSuaTk);
            flpDetailButtons.Controls.Add(BtnThemTK);

            foreach (Button btn in new[] { BtnThemTK, BtnSuaTk, BTnXoaTk, BtnLamtrongTk })
            {
                btn.Height = 36;
                btn.AutoSize = true;
                btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                btn.MinimumSize = new Size(125, 36);
                btn.Padding = new Padding(10, 0, 12, 0);
                btn.Margin = new Padding(10, 0, 0, 0);
            }

            // 3. Tạo nút "Quay lại CSVC" ở góc trên bên phải tiêu đề
            var btnQuayLai = new Button
            {
                Text = "⬅ Quay lại CSVC",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(37, 117, 212),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(165, 38),
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand
            };
            btnQuayLai.FlatAppearance.BorderSize = 0;
            btnQuayLai.Click += (s, e) => khiQuayLai?.Invoke();

            panel5.Padding = new Padding(12);
            panel5.Controls.Add(btnQuayLai);
        }

        #endregion

        #region 3. Trạng thái giao diện

        private void BatTatNhapLieu(bool dangNhapLieu)
        {
            BtnThemTK.Enabled = !dangNhapLieu;
            BtnSuaTk.Enabled = !dangNhapLieu;
            BTnXoaTk.Enabled = !dangNhapLieu;

            BtnLamtrongTk.Enabled = dangNhapLieu;
            BtnLuuTk.Enabled = dangNhapLieu;
            BtnThoatTk.Enabled = dangNhapLieu;

            txtTendangnhap.ReadOnly = !dangNhapLieu;
            txtGmail.ReadOnly = !dangNhapLieu;
            txtMatkhau.ReadOnly = !dangNhapLieu;
            cboVaitro.Enabled = dangNhapLieu;

            txtMataikhoan.ReadOnly = true;
            txtNgaytao.ReadOnly = true;
        }

        private void XoaTrangForm()
        {
            txtMataikhoan.Clear();
            txtTendangnhap.Clear();
            txtGmail.Clear();
            txtMatkhau.Clear();
            txtNgaytao.Clear();

            cboVaitro.SelectedIndex = -1;
            maTaiKhoanChon = "";

            dgvTaikhoan.ClearSelection();
            dgvTaikhoan.CurrentCell = null;
        }

        private void DatLaiTrangThaiXem()
        {
            XoaTrangForm();
            cheDoNhap = 0;
            BatTatNhapLieu(false);
        }

        #endregion

        #region 4. Tải danh sách & Chọn dòng

        private void LoadDanhSachTaiKhoan()
        {
            string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, Gmail, MatKhau, VaiTro, NgayTao
                FROM TaiKhoan
                ORDER BY MaTaiKhoan ASC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var adapter = new SqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        dgvTaikhoan.AutoGenerateColumns = false;
                        dgvTaikhoan.DataSource = dt;
                    }
                }

                dgvTaikhoan.Columns["colNgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvTaikhoan.ClearSelection();
                dgvTaikhoan.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tài khoản: " + ex.Message);
            }
        }

        private void dgvTaikhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTaikhoan.Rows[e.RowIndex];
            maTaiKhoanChon = row.Cells["colMaTaiKhoan"].Value?.ToString() ?? "";

            txtMataikhoan.Text = maTaiKhoanChon;
            txtTendangnhap.Text = row.Cells["colTenDangNhap"].Value?.ToString() ?? "";
            txtGmail.Text = row.Cells["colGmail"].Value?.ToString() ?? "";
            txtMatkhau.Text = row.Cells["colMatKhau"].Value?.ToString() ?? "";
            cboVaitro.Text = row.Cells["colVaiTro"].Value?.ToString() ?? "";

            if (row.Cells["colNgayTao"].Value != null && row.Cells["colNgayTao"].Value != DBNull.Value)
                txtNgaytao.Text = Convert.ToDateTime(row.Cells["colNgayTao"].Value).ToString("dd/MM/yyyy HH:mm");
            else
                txtNgaytao.Clear();
        }

        private void dgvTaikhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
            => dgvTaikhoan_CellClick(sender, e);

        #endregion

        #region 5. CRUD Tài khoản (Thêm, Sửa, Xóa, Lưu)

        private void BtnThemTK_Click(object sender, EventArgs e)
        {
            XoaTrangForm();
            cheDoNhap = 1;
            BatTatNhapLieu(true);
            txtTendangnhap.Focus();
        }

        private void BtnSuaTk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maTaiKhoanChon))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            cheDoNhap = -1;
            txtMatkhau.Clear(); // Để trống nếu không muốn đổi mật khẩu
            BatTatNhapLieu(true);
            txtTendangnhap.Focus();
        }

        private void BTnXoaTk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maTaiKhoanChon))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            if (txtTendangnhap.Text == tenDangNhapHienTai)
            {
                MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan", conn))
                    {
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10).Value = maTaiKhoanChon;
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Xóa tài khoản thành công!");
                            LoadDanhSachTaiKhoan();
                            DatLaiTrangThaiXem();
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
            if (!KiemTraDuLieuNhap()) return;

            string tenDangNhap = txtTendangnhap.Text.Trim();
            string gmail = txtGmail.Text.Trim();
            string matKhau = txtMatkhau.Text;
            string vaiTro = cboVaitro.Text;
            bool coDoiMatKhau = cheDoNhap == 1 || !string.IsNullOrWhiteSpace(matKhau);

            string sql = cheDoNhap == 1
                ? @"INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, Gmail, MatKhau, VaiTro)
                    VALUES (@MaTaiKhoan, @TenDangNhap, @Gmail, @MatKhau, @VaiTro)"
                : coDoiMatKhau
                    ? @"UPDATE TaiKhoan
                        SET TenDangNhap = @TenDangNhap, Gmail = @Gmail, MatKhau = @MatKhau, VaiTro = @VaiTro
                        WHERE MaTaiKhoan = @MaTaiKhoan"
                    : @"UPDATE TaiKhoan
                        SET TenDangNhap = @TenDangNhap, Gmail = @Gmail, VaiTro = @VaiTro
                        WHERE MaTaiKhoan = @MaTaiKhoan";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string maBanGhi = cheDoNhap == 1 ? TaoMaTaiKhoanMoi(conn) : maTaiKhoanChon;

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10).Value = maBanGhi;
                        cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50).Value = tenDangNhap;
                        cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100).Value =
                            string.IsNullOrWhiteSpace(gmail) ? (object)DBNull.Value : gmail;
                        cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;

                        if (coDoiMatKhau)
                            cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 255).Value = matKhau;

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show(cheDoNhap == 1 ? "Thêm tài khoản thành công!" : "Cập nhật tài khoản thành công!");
                            LoadDanhSachTaiKhoan();
                            DatLaiTrangThaiXem();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản cần cập nhật!");
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                if (ex.Message.Contains("UX_TaiKhoan_Gmail") || ex.Message.Contains("Gmail"))
                    MessageBox.Show("Gmail này đã được sử dụng cho tài khoản khác!");
                else
                    MessageBox.Show("Tên đăng nhập đã tồn tại!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu tài khoản: " + ex.Message);
            }
        }

        private void BtnLamtrongTk_Click(object sender, EventArgs e) => XoaTrangForm();

        private void BtnThoatTk_Click(object sender, EventArgs e) => DatLaiTrangThaiXem();

        private void BtnExit_Click(object sender, EventArgs e) => this.Close();

        #endregion

        #region 6. Kiểm tra hợp lệ & Sinh mã tự động

        private bool KiemTraDuLieuNhap()
        {
            if (cheDoNhap != 1 && cheDoNhap != -1)
            {
                MessageBox.Show("Vui lòng nhấn Thêm hoặc Sửa trước!");
                return false;
            }

            string tenDangNhap = txtTendangnhap.Text.Trim();
            string gmail = txtGmail.Text.Trim();
            string matKhau = txtMatkhau.Text;

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                txtTendangnhap.Focus();
                return false;
            }

            if (cheDoNhap == 1 && string.IsNullOrWhiteSpace(gmail))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ Gmail khi tạo tài khoản!");
                txtGmail.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(gmail) && !KiemTraGmailHopLe(gmail))
            {
                MessageBox.Show("Gmail không hợp lệ!\nVui lòng nhập đúng định dạng @gmail.com (ví dụ: ten@gmail.com).",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGmail.Focus();
                return false;
            }

            if (cheDoNhap == 1 && string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtMatkhau.Focus();
                return false;
            }

            if ((cheDoNhap == 1 || !string.IsNullOrWhiteSpace(matKhau)) && !KiemTraMatKhauHopLe(matKhau))
            {
                MessageBox.Show(
                    "Mật khẩu không hợp lệ!\n\n" +
                    "- Tối thiểu 8 ký tự.\n" +
                    "- Có ít nhất 1 chữ hoa.\n" +
                    "- Có ít nhất 1 chữ số.\n" +
                    "- Có ít nhất 1 ký tự đặc biệt.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatkhau.Focus();
                return false;
            }

            if (cboVaitro.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn vai trò!");
                cboVaitro.Focus();
                return false;
            }

            return true;
        }

        private bool KiemTraMatKhauHopLe(string matKhau)
        {
            return matKhau.Length >= 8
                && Regex.IsMatch(matKhau, "[A-Z]")
                && Regex.IsMatch(matKhau, "[0-9]")
                && Regex.IsMatch(matKhau, @"[^a-zA-Z0-9\s]");
        }

        private bool KiemTraGmailHopLe(string gmail)
        {
            return !string.IsNullOrWhiteSpace(gmail)
                && Regex.IsMatch(gmail, @"^[a-zA-Z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase);
        }

        private string TaoMaTaiKhoanMoi(SqlConnection conn)
        {
            int so = 1;
            while (true)
            {
                string ma = "TK" + so.ToString("D3");
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan", conn))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.VarChar, 10).Value = ma;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        return ma;
                }
                so++;
            }
        }

        #endregion

        #region 7. Sự kiện Designer trống

        private void FrmTaikhoan_Load(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }

        #endregion
    }
}