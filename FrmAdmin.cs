using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace QuanLyCoSoVatChat
{
    public partial class FrmAdmin : Form
    {
        #region 1. Khai báo biến & Khởi tạo

        private int cheDoNhap = 0; // 0: Xem | 1: Thêm mới | -1: Cập nhật
        private string maDangChon = "";
        private readonly string vaiTro;
        private readonly string tenDangNhapHienTai;

        // Form con đang nhúng trong pnlMain
        private Form trangConHienTai = null;

        // Bảng màu menu sidebar
        private readonly Color mauMenuMacDinh = Color.FromArgb(20, 38, 60);
        private readonly Color mauMenuDangChon = Color.FromArgb(34, 58, 88);
        private readonly Color mauMenuThongBao = Color.FromArgb(180, 83, 9);

        public FrmAdmin(string vaitrodangnhap, string tendangnhap)
        {
            InitializeComponent();

            vaiTro = vaitrodangnhap?.Trim() ?? "";
            tenDangNhapHienTai = tendangnhap?.Trim() ?? "";

            dgvCosovatchat.AutoGenerateColumns = false;
            txtMa.ReadOnly = true;
            txtNgaynhap.ReadOnly = true;

            loadLoai();
            loadData();
            NapGoiYTimKiem();
            PhanQuyen();

            if (LaAdmin)
            {
                BatTatNhapLieu(false);
                KiemTraThongBaoQuenMatKhau(false);
                KiemTraThongBaoBaoHong(false);
            }
        }

        private bool LaAdmin => string.Equals(vaiTro, "Admin", StringComparison.OrdinalIgnoreCase);

        private string TaoMaMoi() => DateTime.Now.ToString("yyyyMMddHHmmssfff");

        #endregion

        #region 2. Phân quyền & Trạng thái giao diện

        private void PhanQuyen()
        {
            bool laAdmin = LaAdmin;

            // 1. Ẩn/hiện các chức năng quản trị trên Sidebar & thanh nút chi tiết
            btnThemloai.Visible = laAdmin;
            btnNhapexcel.Visible = laAdmin;
            btnnewuser.Visible = laAdmin;
            btnPheDuyetMK.Visible = laAdmin;
            flpDetailButtons.Visible = laAdmin;

            // Các chức năng dùng chung cho cả Admin và User
            btnDanhSach.Visible = true;
            btnTrangThai.Visible = true;
            btnXuatExcel.Visible = true;
            btnDongmain.Visible = true;
            btnTimkiem.Visible = true;
            btnLoadtable.Visible = true;

            // 2. Khóa/mở các ô nhập liệu chi tiết (Mã và Ngày nhập luôn tự động sinh)
            txtMa.ReadOnly = true;
            txtNgaynhap.ReadOnly = true;
            txtTen.ReadOnly = !laAdmin;
            txtPhong.ReadOnly = !laAdmin;
            txtSoluong.ReadOnly = !laAdmin;
            txtGhichu.ReadOnly = !laAdmin;
            cboLoai.Enabled = laAdmin;
            cboTinhtrang.Enabled = laAdmin;

            // 3. Đồng bộ tiêu đề theo vai trò
            if (laAdmin)
            {
                this.Text = $"Quản lý cơ sở vật chất - Admin ({tenDangNhapHienTai})";
                label1.Text = "HỆ THỐNG QUẢN LÝ CƠ SỞ VẬT CHẤT";
                label2.Text = "Thông tin bản ghi";
                btnTrangThai.Text = "🛠   Quản lý trạng thái";
                panel3.Height = 275;
            }
            else
            {
                this.Text = $"Quản lý cơ sở vật chất - User ({tenDangNhapHienTai})";
                label1.Text = "HỆ THỐNG TRA CỨU & BÁO HỎNG CƠ SỞ VẬT CHẤT";
                label2.Text = "Chi tiết cơ sở vật chất (Chỉ xem)";
                btnTrangThai.Text = "🛠   Báo hỏng / Trạng thái";
                panel3.Height = 230;
            }
        }

        private void BatTatNhapLieu(bool dangNhapLieu)
        {
            if (!LaAdmin) return;

            btnThem.Enabled = !dangNhapLieu;
            btnCapnhat.Enabled = !dangNhapLieu;
            btnXoa.Enabled = !dangNhapLieu;

            btnLamtrong.Enabled = dangNhapLieu;
            btnLuu.Enabled = dangNhapLieu;
            btnThoat.Enabled = dangNhapLieu;

            btnNhapexcel.Enabled = !dangNhapLieu;
            btnThemloai.Enabled = !dangNhapLieu;
            btnnewuser.Enabled = !dangNhapLieu;
            btnXuatExcel.Enabled = !dangNhapLieu;
            btnPheDuyetMK.Enabled = !dangNhapLieu;
            btnTrangThai.Enabled = !dangNhapLieu;
        }

        private void XoaTrangForm()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtSoluong.Clear();
            txtNgaynhap.Clear();
            txtPhong.Clear();
            txtGhichu.Clear();

            cboLoai.SelectedIndex = -1;
            cboLoai.Text = "";
            cboTinhtrang.SelectedIndex = -1;

            maDangChon = "";
            dgvCosovatchat.ClearSelection();
        }

        #endregion

        #region 3. Điều hướng trang nhúng trong pnlMain

        private void HienThiGiaoDienChinh(bool hien)
        {
            panel1.Visible = hien;
            pnlSearch.Visible = hien;
            panel2.Visible = hien;
            panel3.Visible = hien;
        }

        private void DatMenuDangChon(Button nutDangChon)
        {
            btnDanhSach.BackColor = mauMenuMacDinh;
            btnThemloai.BackColor = mauMenuMacDinh;
            btnNhapexcel.BackColor = mauMenuMacDinh;
            btnnewuser.BackColor = mauMenuMacDinh;

            if (!btnPheDuyetMK.Text.Contains("("))
                btnPheDuyetMK.BackColor = mauMenuMacDinh;

            if (!btnTrangThai.Text.Contains("("))
                btnTrangThai.BackColor = mauMenuMacDinh;

            if (nutDangChon != null)
                nutDangChon.BackColor = mauMenuDangChon;
        }

        private void loadData()
        {
            string sql = @"
                SELECT
                    c.Ma,
                    c.Ten,
                    c.MaLoai,
                    ISNULL(l.TenLoai, N'Chưa phân loại') AS Loai,
                    c.PhongKhuVuc,
                    c.SoLuong,
                    c.TinhTrang,
                    c.NgayNhap,
                    c.GhiChu
                FROM CoSoVatChat c
                LEFT JOIN LoaiCoSoVatChat l
    ON LTRIM(RTRIM(c.MaLoai)) = LTRIM(RTRIM(l.MaLoai))
                ORDER BY c.Ma";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var adapter = new SqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        dgvCosovatchat.AutoGenerateColumns = false;
                        dgvCosovatchat.DataSource = dt;
                    }
                }

                if (dgvCosovatchat.Columns.Contains("ColNgaynhap"))
                    dgvCosovatchat.Columns["ColNgaynhap"].DefaultCellStyle.Format = "yyyy-MM-dd";

                dgvCosovatchat.ClearSelection();
                dgvCosovatchat.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadLoai()
        {
            string sql = "SELECT MaLoai, TenLoai FROM LoaiCoSoVatChat ORDER BY MaLoai ASC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var adapter = new SqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        cboLoai.DataSource = dt;
                        cboLoai.DisplayMember = "TenLoai";
                        cboLoai.ValueMember = "MaLoai";
                        cboLoai.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách loại: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DongTrangCon(bool taiLaiDuLieu = true)
        {
            if (trangConHienTai != null)
            {
                pnlMain.Controls.Remove(trangConHienTai);
                trangConHienTai.Dispose();
                trangConHienTai = null;
            }

            HienThiGiaoDienChinh(true);
            DatMenuDangChon(btnDanhSach);

            if (taiLaiDuLieu)
            {
                loadLoai();
                loadData();
                NapGoiYTimKiem();

                if (LaAdmin)
                {
                    KiemTraThongBaoQuenMatKhau(false);
                    KiemTraThongBaoBaoHong(false);
                }
            }
        }

        private void MoTrangCon(Form formMoi, Button nutMenu, Action<Action> cauHinhNhung)
        {
            if (trangConHienTai != null && trangConHienTai.GetType() == formMoi.GetType())
            {
                formMoi.Dispose();
                return;
            }

            DongTrangCon(taiLaiDuLieu: false);
            HienThiGiaoDienChinh(false);

            trangConHienTai = formMoi;
            trangConHienTai.TopLevel = false;
            trangConHienTai.FormBorderStyle = FormBorderStyle.None;
            trangConHienTai.Dock = DockStyle.Fill;

            cauHinhNhung(() => DongTrangCon(taiLaiDuLieu: true));

            pnlMain.Controls.Add(trangConHienTai);
            trangConHienTai.Show();

            DatMenuDangChon(nutMenu);
        }

        #endregion

        #region 4. Sự kiện Menu Sidebar

        private void btnLoadtable_Click(object sender, EventArgs e)
        {
            DongTrangCon(taiLaiDuLieu: true);
            XoaTrangForm();
            txtTimkiem.Clear();
        }

        private void btnThemloai_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

            var frm = new LoaiCoSoVatChat();
            MoTrangCon(frm, btnThemloai, onBack => frm.CheDoNhung(onBack));
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            var frm = new FrmTrangthai(vaiTro, tenDangNhapHienTai, maDangChon);
            MoTrangCon(frm, btnTrangThai, onBack => frm.CheDoNhung(onBack));
        }

        private void button2_Click(object sender, EventArgs e) // Nút Nhập Excel
        {
            if (!LaAdmin) return;

            var frm = new Themexcel();
            MoTrangCon(frm, btnNhapexcel, onBack => frm.CheDoNhung(onBack));
        }

        private void btnnewuser_Click(object sender, EventArgs e) // Nút Quản lý tài khoản
        {
            if (!LaAdmin) return;

            var frm = new FrmTaikhoan(vaiTro, tenDangNhapHienTai);
            MoTrangCon(frm, btnnewuser, onBack => frm.CheDoNhung(onBack));
        }

        private void btnPheDuyetMK_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

            var frm = new FrmPheDuyetMatKhau();
            MoTrangCon(frm, btnPheDuyetMK, onBack => frm.CheDoNhung(onBack));
        }

        private void btnDongmain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đóng chương trình không?", "Xác nhận đóng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        #endregion

        #region 5. CRUD Cơ sở vật chất (Chỉ Admin)

        private bool KiemTraTrungTen(string ten)
        {
            string sql = cheDoNhap == 1
                ? "SELECT COUNT(*) FROM CoSoVatChat WHERE Ten = @Ten"
                : "SELECT COUNT(*) FROM CoSoVatChat WHERE Ten = @Ten AND Ma <> @Ma";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Ten", ten.Trim());
                    if (cheDoNhap == -1)
                        cmd.Parameters.AddWithValue("@Ma", maDangChon);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        private void dgvCosovatchat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCosovatchat.Rows[e.RowIndex];
            maDangChon = Convert.ToString(row.Cells["colma"].Value) ?? "";

            txtMa.Text = maDangChon;
            txtTen.Text = row.Cells["colTen"].Value?.ToString() ?? "";
            cboLoai.Text = row.Cells["colLoai"].Value?.ToString() ?? "";
            txtPhong.Text = row.Cells["colPhong"].Value?.ToString() ?? "";
            txtSoluong.Text = row.Cells["ColSoluong"].Value?.ToString() ?? "";
            cboTinhtrang.Text = row.Cells["colTinhtrang"].Value?.ToString() ?? "";
            txtGhichu.Text = row.Cells["ColGhichu"].Value?.ToString() ?? "";

            if (row.Cells["ColNgaynhap"].Value != null && row.Cells["ColNgaynhap"].Value != DBNull.Value)
                txtNgaynhap.Text = Convert.ToDateTime(row.Cells["ColNgaynhap"].Value).ToString("yyyy-MM-dd");
            else
                txtNgaynhap.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

            XoaTrangForm();
            txtMa.Text = "(Tự động tạo khi lưu)";
            txtNgaynhap.Text = DateTime.Today.ToString("yyyy-MM-dd");
            cheDoNhap = 1;
            BatTatNhapLieu(true);
            txtTen.Focus();
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

            if (dgvCosovatchat.SelectedRows.Count == 0 || string.IsNullOrEmpty(maDangChon))
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            cheDoNhap = -1;
            BatTatNhapLieu(true);
            MessageBox.Show("Đã chọn dữ liệu, hãy sửa thông tin rồi ấn Lưu.");
            txtTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

            if (dgvCosovatchat.SelectedRows.Count == 0 || string.IsNullOrEmpty(maDangChon))
            {
                MessageBox.Show("Hãy chọn dòng cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                using (var cmd = new SqlCommand("DELETE FROM CoSoVatChat WHERE Ma = @Ma", conn))
                {
                    cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 30).Value = maDangChon;
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Xóa thành công!");
            loadData();
            NapGoiYTimKiem();
            XoaTrangForm();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

            if (cheDoNhap != 1 && cheDoNhap != -1)
            {
                MessageBox.Show("Vui lòng nhấn Thêm hoặc Cập nhật trước khi Lưu!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên cơ sở vật chất!");
                txtTen.Focus();
                return;
            }

            if (cheDoNhap == 1 && KiemTraTrungTen(txtTen.Text))
            {
                MessageBox.Show("Tên cơ sở vật chất đã tồn tại!");
                txtTen.Focus();
                return;
            }

            if (cboLoai.SelectedIndex == -1 || cboLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại cơ sở vật chất!");
                cboLoai.Focus();
                return;
            }

            if (!int.TryParse(txtSoluong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên không âm!");
                txtSoluong.Focus();
                return;
            }

            if (cboTinhtrang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tình trạng!");
                cboTinhtrang.Focus();
                return;
            }

            DateTime ngayNhap;
            if (cheDoNhap == 1)
            {
                ngayNhap = DateTime.Today;
                txtNgaynhap.Text = ngayNhap.ToString("yyyy-MM-dd");
            }
            else if (!DateTime.TryParseExact(txtNgaynhap.Text.Trim(), "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out ngayNhap))
            {
                MessageBox.Show("Ngày nhập không hợp lệ!");
                return;
            }

            string maBanGhi = cheDoNhap == 1 ? TaoMaMoi() : maDangChon;
            string sql = cheDoNhap == 1
                ? @"INSERT INTO CoSoVatChat (Ma, Ten, MaLoai, PhongKhuVuc, SoLuong, TinhTrang, NgayNhap, GhiChu)
                    VALUES (@Ma, @Ten, @MaLoai, @PhongKhuVuc, @SoLuong, @TinhTrang, @NgayNhap, @GhiChu)"
                : @"UPDATE CoSoVatChat
                    SET Ten = @Ten, MaLoai = @MaLoai, PhongKhuVuc = @PhongKhuVuc,
                        SoLuong = @SoLuong, TinhTrang = @TinhTrang, NgayNhap = @NgayNhap, GhiChu = @GhiChu
                    WHERE Ma = @Ma";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 30).Value = maBanGhi;
                        cmd.Parameters.AddWithValue("@Ten", txtTen.Text.Trim());
                        cmd.Parameters.Add("@MaLoai", SqlDbType.VarChar, 30).Value = Convert.ToString(cboLoai.SelectedValue);
                        cmd.Parameters.AddWithValue("@PhongKhuVuc", string.IsNullOrWhiteSpace(txtPhong.Text) ? (object)DBNull.Value : txtPhong.Text.Trim());
                        cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmd.Parameters.AddWithValue("@TinhTrang", cboTinhtrang.Text);
                        cmd.Parameters.Add("@NgayNhap", SqlDbType.Date).Value = ngayNhap.Date;
                        cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(txtGhichu.Text) ? (object)DBNull.Value : txtGhichu.Text.Trim());

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show(cheDoNhap == 1 ? "Thêm cơ sở vật chất thành công!" : "Cập nhật cơ sở vật chất thành công!");
                            loadData();
                            NapGoiYTimKiem();
                            XoaTrangForm();
                            cheDoNhap = 0;
                            BatTatNhapLieu(false);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu cần cập nhật!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
            }
        }

        private void btnLamtrong_Click(object sender, EventArgs e)
        {
            string giuMa = txtMa.Text;
            string giuNgay = txtNgaynhap.Text;
            XoaTrangForm();
            if (cheDoNhap == 1)
            {
                txtMa.Text = giuMa;
                txtNgaynhap.Text = giuNgay;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            XoaTrangForm();
            cheDoNhap = 0;
            BatTatNhapLieu(false);
        }

        #endregion

        #region 6. Tìm kiếm & Xuất Excel (Dùng chung)

        private void NapGoiYTimKiem()
        {
            var danhSachGoiY = new AutoCompleteStringCollection();

            if (dgvCosovatchat.DataSource is DataTable dt)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string ten = row["Ten"]?.ToString() ?? "";
                    string loai = row["Loai"]?.ToString() ?? "";
                    string phong = row["PhongKhuVuc"]?.ToString() ?? "";

                    if (!string.IsNullOrWhiteSpace(ten)) danhSachGoiY.Add(ten);
                    if (!string.IsNullOrWhiteSpace(loai)) danhSachGoiY.Add(loai);
                    if (!string.IsNullOrWhiteSpace(phong)) danhSachGoiY.Add(phong);
                }
            }

            txtTimkiem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTimkiem.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTimkiem.AutoCompleteCustomSource = danhSachGoiY;
        }

        private void ThucHienTimKiem()
        {
            string sql = @"
                SELECT c.Ma, c.Ten, c.MaLoai, ISNULL(l.TenLoai, N'Chưa phân loại') AS Loai, c.PhongKhuVuc,
                       c.SoLuong, c.TinhTrang, c.NgayNhap, c.GhiChu
                FROM CoSoVatChat c
                LEFT JOIN LoaiCoSoVatChat l
    ON LTRIM(RTRIM(c.MaLoai)) = LTRIM(RTRIM(l.MaLoai))
                WHERE c.Ten LIKE @TuKhoa
                   OR l.TenLoai LIKE @TuKhoa
                   OR c.PhongKhuVuc LIKE @TuKhoa
                ORDER BY c.Ma ASC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuKhoa", "%" + txtTimkiem.Text.Trim() + "%");

                        var adapter = new SqlDataAdapter(cmd);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        dgvCosovatchat.AutoGenerateColumns = false;
                        dgvCosovatchat.DataSource = dt;

                        if (dgvCosovatchat.Columns.Contains("ColNgaynhap"))
                            dgvCosovatchat.Columns["ColNgaynhap"].DefaultCellStyle.Format = "yyyy-MM-dd";

                        if (dt.Rows.Count == 0)
                            MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e) => ThucHienTimKiem();

        private void txtTimkiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ThucHienTimKiem();
            }
        }

        private void button1_Click_1(object sender, EventArgs e) // Nút Xuất Excel
        {
            if (dgvCosovatchat.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất ra Excel!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Chọn nơi lưu file Excel";
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "DanhSachCoSoVatChat_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("CoSoVatChat");
                        var visibleCols = dgvCosovatchat.Columns
                            .Cast<DataGridViewColumn>()
                            .Where(c => c.Visible)
                            .OrderBy(c => c.DisplayIndex)
                            .ToList();

                        int tongSoCot = visibleCols.Count;

                        ws.Cell(1, 1).Value = "DANH SÁCH CƠ SỞ VẬT CHẤT";
                        ws.Range(1, 1, 1, tongSoCot).Merge();
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 15;
                        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(2, 1).Value = "Ngày xuất báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                        ws.Range(2, 1, 2, tongSoCot).Merge();
                        ws.Cell(2, 1).Style.Font.Italic = true;
                        ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        int dongHeader = 4;
                        for (int c = 0; c < tongSoCot; c++)
                        {
                            var cell = ws.Cell(dongHeader, c + 1);
                            cell.Value = visibleCols[c].HeaderText;
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontColor = XLColor.White;
                            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(20, 38, 60);
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }

                        int dongHienTai = dongHeader + 1;
                        foreach (DataGridViewRow row in dgvCosovatchat.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int c = 0; c < tongSoCot; c++)
                            {
                                object giaTri = row.Cells[visibleCols[c].Index].Value;
                                var cell = ws.Cell(dongHienTai, c + 1);

                                if (giaTri == null || giaTri == DBNull.Value)
                                    cell.Value = "";
                                else if (giaTri is DateTime dt)
                                {
                                    cell.Value = dt.ToString("yyyy-MM-dd");
                                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                }
                                else if (int.TryParse(giaTri.ToString(), out int so) && visibleCols[c].Name == "ColSoluong")
                                {
                                    cell.Value = so;
                                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                }
                                else
                                    cell.Value = giaTri.ToString();
                            }
                            dongHienTai++;
                        }

                        var vungBang = ws.Range(dongHeader, 1, dongHienTai - 1, tongSoCot);
                        vungBang.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        vungBang.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        ws.Columns().AdjustToContents();

                        workbook.SaveAs(sfd.FileName);
                    }

                    if (MessageBox.Show("Xuất file Excel thành công!\nBạn có muốn mở file ngay bây giờ không?",
                        "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region 7. Kiểm tra thông báo cho Admin

        private void KiemTraThongBaoQuenMatKhau(bool hienHopThoai)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string sql = "SELECT COUNT(*) FROM YeuCauQuenMatKhau WHERE TrangThai = N'Chờ duyệt'";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        int soYeuCau = Convert.ToInt32(cmd.ExecuteScalar());
                        if (soYeuCau > 0)
                        {
                            btnPheDuyetMK.Text = $"🔑   Quên mật khẩu ({soYeuCau})";
                            btnPheDuyetMK.BackColor = mauMenuThongBao;

                            if (hienHopThoai && MessageBox.Show(
                                $"Hiện có {soYeuCau} yêu cầu cấp lại mật khẩu đang chờ duyệt.\nBạn có muốn mở danh sách để xử lý ngay không?",
                                "Yêu cầu quên mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                            {
                                btnPheDuyetMK_Click(null, EventArgs.Empty);
                            }
                        }
                        else
                        {
                            btnPheDuyetMK.Text = "🔑   Quên mật khẩu";
                            if (trangConHienTai is not FrmPheDuyetMatKhau)
                                btnPheDuyetMK.BackColor = mauMenuMacDinh;
                        }
                    }
                }
            }
            catch { }
        }

        private void KiemTraThongBaoBaoHong(bool hienHopThoai)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string sql = "SELECT COUNT(*) FROM BaoCaoHuHong WHERE TrangThaiXuLy = N'Chờ xử lý'";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        int soBaoCao = Convert.ToInt32(cmd.ExecuteScalar());
                        if (soBaoCao > 0)
                        {
                            btnTrangThai.Text = $"🛠   QL Trạng thái ({soBaoCao})";
                            btnTrangThai.BackColor = mauMenuThongBao;

                            if (hienHopThoai && MessageBox.Show(
                                $"Có {soBaoCao} báo cáo hư hỏng cơ sở vật chất đang chờ xử lý.\nBạn có muốn mở danh sách để kiểm tra ngay không?",
                                "Thông báo báo hỏng CSVC", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            {
                                btnTrangThai_Click(null, EventArgs.Empty);
                            }
                        }
                        else
                        {
                            btnTrangThai.Text = "🛠   Quản lý trạng thái";
                            if (trangConHienTai is not FrmTrangthai)
                                btnTrangThai.BackColor = mauMenuMacDinh;
                        }
                    }
                }
            }
            catch { }
        }

        #endregion

        #region 8. Sự kiện Designer trống

        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void flpMenu_Paint(object sender, PaintEventArgs e) { }
        private void lblBrand_Click(object sender, EventArgs e) { }
        private void txtTen_TextChanged(object sender, EventArgs e) { }
        private void txtTimkiem_TextChanged(object sender, EventArgs e) { }
        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dgvCosovatchat_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        #endregion
    }
}