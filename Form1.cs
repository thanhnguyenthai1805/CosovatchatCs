using Microsoft.Data.SqlClient;
using System.Data;
using ExcelDataReader;
using System.Data;
using System.IO;
using System.Text;
using ClosedXML.Excel;
using System.Diagnostics;
namespace QuanLyCoSoVatChat
{
    public partial class Form1 : Form
    {
        private string TaoMa()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }
        private int tim = 0;
        private string chon = "";
        private string vaiTro;
        private string vaitrodangnhaptk;
        private readonly Color navyDark = Color.FromArgb(25, 42, 65);
        private readonly Color navyHover = Color.FromArgb(45, 65, 95);
        private readonly Color navyBorder = Color.FromArgb(55, 80, 115);
        public Form1(string vaitrodangnhap, string tendangnhap)
        {

            InitializeComponent();
            vaiTro = vaitrodangnhap;
            vaitrodangnhaptk = tendangnhap;
            txtMa.ReadOnly = true;
            txtNgaynhap.ReadOnly = true;
            loadLoai();
            loadData();
            phanquyen();
            onOff(false);
           
                
            if (vaiTro == "Admin")
            {
                KiemTraThongBaoQuenMatKhau(false);
                KiemTraThongBaoBaoHong(false);
            }

        }
        private void StyleSidebarButton(Button btn, string text, int tabIndex)
        {
            btn.BackColor = navyDark;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderColor = navyBorder;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = navyHover;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.Margin = new Padding(0, 0, 0, 10);
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.Size = new Size(215, 46);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }
        private void StyleFieldLabel(Label lbl, string text)
        {
            lbl.Anchor = AnchorStyles.Left;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 41, 59);
            lbl.Text = text;
        }
        private void phanquyen()
        {
            bool laAddmin = vaiTro == "Admin";
            btnThem.Visible = laAddmin;
            btnCapnhat.Visible = laAddmin;
            btnXoa.Visible = laAddmin;
            btnLuu.Visible = laAddmin;
            btnLamtrong.Visible = laAddmin;
            btnThoat.Visible = laAddmin;
            btnNhapexcel.Visible = laAddmin;
            btnThemloai.Visible = laAddmin;
            btnnewuser.Visible = laAddmin;
            btnXuatExcel.Visible = laAddmin;
            btnPheDuyetMK.Visible = laAddmin;

            btnDanhSach.Visible = true;
            btnDongmain.Visible = true;
            btnTimkiem.Visible = true;
            btnLoadtable.Visible = true;
            btnXuatExcel.Visible = true;
            txtTen.ReadOnly = !laAddmin;
            txtPhong.ReadOnly = !laAddmin;
            txtSoluong.ReadOnly = !laAddmin;
            txtNgaynhap.ReadOnly = true;
            txtGhichu.ReadOnly = !laAddmin;
            this.Text = laAddmin ? "Quản lý cơ sở vật chất - Admin" : "Quản lý cơ sở vật chất - User";
            btnTrangThai.Visible = true;
            btnTrangThai.Text = laAddmin ? "🛠   Quản lý trạng thái" : "🛠   Báo hỏng / Trạng thái";
        }
        private void clearForm()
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
            chon = "";
            dgvCosovatchat.ClearSelection();
        }
        private bool kiemtraten(string ten)
        {
            string sql;
            if (tim == 1)
            {
                sql = "select count(*) from cosovatchat where ten = @ten";
            }
            else
            {
                sql = "select count(*) from cosovatchat where ten = @ten and ma <> @ma ";
            }
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", ten.Trim());
                    if (tim == -1)
                    {
                        cmd.Parameters.AddWithValue("@ma", chon);
                    }
                    int dem = Convert.ToInt32(cmd.ExecuteScalar());
                    return dem > 0;
                }
            }
        }
        private HashSet<string> LayDanhSachLoai()
        {
            HashSet<string> danhSach = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase
            );

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT TenLoai FROM LoaiCoSoVatChat";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(reader["TenLoai"].ToString().Trim());
                    }
                }
            }

            return danhSach;
        }
        private void onOff(Boolean a)
        {
            btnThem.Enabled = !a;
            btnCapnhat.Enabled = !a;
            btnLamtrong.Enabled = !a;
            btnXoa.Enabled = !a;
            btnLuu.Enabled = a;
            btnThoat.Enabled = a;
            btnNhapexcel.Enabled = !a;
            btnThemloai.Enabled = !a;
            btnnewuser.Enabled = !a;
            btnXuatExcel.Enabled = !a;
            btnPheDuyetMK.Enabled = !a;
            btnTrangThai.Enabled = !a;
        }

        private HashSet<string> LayDanhSachTinhTrang()
        {
            HashSet<string> danhSach = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase
            );

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT TenTinhTrang FROM TinhTrangCoSoVatChat";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(reader["TenTinhTrang"].ToString().Trim());
                    }
                }
            }

            return danhSach;
        }
        private List<string> KiemTraDuLieuExcel(
    DataRow row,
    HashSet<string> danhSachLoai,
    HashSet<string> danhSachTinhTrang)
        {
            List<string> loi = new List<string>();

            string ten = row["Ten"]?.ToString().Trim() ?? "";
            string loai = row["Loai"]?.ToString().Trim() ?? "";
            string phong = row["PhongKhuVuc"]?.ToString().Trim() ?? "";
            string tinhTrang = row["TinhTrang"]?.ToString().Trim() ?? "";
            string soLuongText = row["SoLuong"]?.ToString().Trim() ?? "";

            if (string.IsNullOrWhiteSpace(ten))
                loi.Add("Tên không được để trống");

            if (!danhSachLoai.Contains(loai))
                loi.Add("Loại không tồn tại trong SQL");

            if (string.IsNullOrWhiteSpace(phong))
                loi.Add("Phòng/Khu vực không được để trống");

            if (!int.TryParse(soLuongText, out int soLuong) || soLuong < 0)
                loi.Add("Số lượng phải là số nguyên không âm");

            if (!danhSachTinhTrang.Contains(tinhTrang))
                loi.Add("Tình trạng không tồn tại trong SQL");

            return loi;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvCosovatchat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCosovatchat.SelectedRows.Count == 0 || chon == "")
            {
                MessageBox.Show("Hãy chọn dòng cần xóa!");
                return;
            }

            string ma = Convert.ToString(
                dgvCosovatchat.CurrentRow.Cells["colma"].Value
            );

            if (MessageBox.Show("Bạn có chắc muốn xóa không?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = "DELETE FROM CoSoVatChat WHERE Ma = @Ma";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 30).Value = ma;

                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Xóa thành công!");
            chon = "";
            loadData();
            clearForm();
        }

        private void dgvCosovatchat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCosovatchat.Rows[e.RowIndex];
            chon = Convert.ToString(row.Cells["colma"].Value);
            txtMa.Text = row.Cells["colma"].Value?.ToString() ?? "";
            txtTen.Text = row.Cells["colTen"].Value?.ToString() ?? "";
            cboLoai.Text = row.Cells["colLoai"].Value?.ToString() ?? "";
            txtPhong.Text = row.Cells["colPhong"].Value?.ToString() ?? "";
            txtSoluong.Text = row.Cells["colSoluong"].Value?.ToString() ?? "";
            cboTinhtrang.Text = row.Cells["colTinhtrang"].Value?.ToString() ?? "";
            if (row.Cells["colNgaynhap"].Value != null &&
                row.Cells["colNgaynhap"].Value != DBNull.Value)
            {
                txtNgaynhap.Text = Convert.ToDateTime(row.Cells["colNgaynhap"].Value).ToString("yyyy-MM-dd");
            }
            else
            {
                txtNgaynhap.Clear();
            }
            txtGhichu.Text = row.Cells["colGhichu"].Value?.ToString() ?? "";

        }

        private void btnLamtrong_Click(object sender, EventArgs e)
        {
            clearForm();
        }
        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            txtNgaynhap.Text = DateTime.Today.ToString("yyyy-MM-dd");
            clearForm();
            onOff(true);
            tim = 1;
            txtNgaynhap.ReadOnly = true;
            txtTen.Focus();
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (dgvCosovatchat.SelectedRows.Count == 0 || chon == "")
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa");
                return;
            }
            DataGridViewRow row = dgvCosovatchat.CurrentRow;

            chon = Convert.ToString(row.Cells["colma"].Value);

            txtTen.Text = row.Cells["colTen"].Value?.ToString() ?? "";
            cboLoai.Text = row.Cells["colLoai"].Value?.ToString() ?? "";
            txtPhong.Text = row.Cells["colPhong"].Value?.ToString() ?? "";
            txtSoluong.Text = row.Cells["colSoluong"].Value?.ToString() ?? "";
            cboTinhtrang.Text = row.Cells["colTinhtrang"].Value?.ToString() ?? "";
            if (row.Cells["colNgaynhap"].Value != null &&
                row.Cells["colNgaynhap"].Value != DBNull.Value)
            {
                txtNgaynhap.Text = Convert.ToDateTime(row.Cells["colNgaynhap"].Value).ToString("yyyy-MM-dd");
            }
            else
            {
                txtNgaynhap.Clear();
            }

            txtGhichu.Text = dgvCosovatchat.CurrentRow.Cells["colghichu"].Value?.ToString();
            tim = -1;
            MessageBox.Show("Đã chọn dữ liệu hãy sửa thông tin rồi ấn lưu");
            onOff(true);
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu bắt buộc
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên cơ sở vật chất!");
                txtTen.Focus();
                return;
            }

            // 2. Chỉ kiểm tra trùng tên khi thêm mới
            if (tim == 1)
            {
                if (kiemtraten(txtTen.Text.Trim()))
                {
                    MessageBox.Show("Tên cơ sở vật chất đã tồn tại!");
                    txtTen.Focus();
                    return;
                }
            }

            // 3. Kiểm tra loại
            if (cboLoai.SelectedIndex == -1 ||
                cboLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại cơ sở vật chất!");
                cboLoai.Focus();
                return;
            }

            // Lấy mã loại từ ComboBox
            string maLoai = Convert.ToString(cboLoai.SelectedValue);
            try
            {
                maLoai = Convert.ToString(cboLoai.SelectedValue);
            }
            catch
            {
                MessageBox.Show("Vui lòng chọn loại hợp lệ!");
                cboLoai.Focus();
                return;
            }

            // 4. Kiểm tra số lượng
            if (!int.TryParse(txtSoluong.Text, out int soLuong) ||
                soLuong < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên không âm!");
                txtSoluong.Focus();
                return;
            }

            // 5. Kiểm tra tình trạng
            if (cboTinhtrang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tình trạng!");
                cboTinhtrang.Focus();
                return;
            }

            // 6. Kiểm tra ngày nhập
            DateTime ngayNhap;

            // Nếu đang thêm mới: tự động lấy ngày hiện tại
            if (tim == 1)
            {
                ngayNhap = DateTime.Today;
                txtNgaynhap.Text = ngayNhap.ToString("yyyy-MM-dd");
            }
            // Nếu đang cập nhật: giữ ngày nhập đang hiển thị
            else
            {
                if (!DateTime.TryParseExact(
                    txtNgaynhap.Text.Trim(),
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out ngayNhap))
                {
                    MessageBox.Show("Ngày nhập không hợp lệ!");
                    return;
                }
            }

            txtNgaynhap.ReadOnly = true;



            // 7. Kiểm tra chế độ Thêm hoặc Cập nhật
            if (tim != 1 && tim != -1)
            {
                MessageBox.Show(
                    "Vui lòng nhấn Thêm hoặc Cập nhật trước khi Lưu!");
                return;
            }

            if (tim == -1 && string.IsNullOrWhiteSpace(chon))
            {
                MessageBox.Show("Vui lòng chọn cơ sở vật chất cần cập nhật!");
                return;
            }

            // 8. Câu SQL: dùng MaLoai thay cho Loai

            string ma = "";


            if (tim == 1)
            {
                ma = TaoMa();
            }
            else
            {
                // Cập nhật thì giữ nguyên mã cũ
                ma = chon;
            }
            string sql;
            if (tim == 1)
            {
                sql = @"
            INSERT INTO CoSoVatChat
                (ma,Ten, MaLoai, PhongKhuVuc, SoLuong,
                 TinhTrang, NgayNhap, GhiChu)
            VALUES
                (@ma,@Ten, @MaLoai, @PhongKhuVuc, @SoLuong,
                 @TinhTrang, @NgayNhap, @GhiChu)";

            }
            else
            {
                sql = @"
            UPDATE CoSoVatChat
            SET Ten = @Ten,
                MaLoai = @MaLoai,
                PhongKhuVuc = @PhongKhuVuc,
                SoLuong = @SoLuong,
                TinhTrang = @TinhTrang,
                NgayNhap = @NgayNhap,
                GhiChu = @GhiChu
            WHERE Ma = @Ma";

            }
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 30)
                             .Value = ma;
                        // 9. Truyền tham số vào câu SQL
                        cmd.Parameters.AddWithValue(
                            "@Ten", txtTen.Text.Trim());
                        // Quan trọng: lưu mã loại, không lưu tên loại
                        cmd.Parameters.Add("@MaLoai", SqlDbType.VarChar, 30)
                                          .Value = maLoai;

                        cmd.Parameters.AddWithValue(
                            "@PhongKhuVuc",
                            string.IsNullOrWhiteSpace(txtPhong.Text)
                                ? (object)DBNull.Value
                                : txtPhong.Text.Trim());

                        cmd.Parameters.AddWithValue("@SoLuong", soLuong);

                        cmd.Parameters.AddWithValue(
                            "@TinhTrang", cboTinhtrang.Text);

                        cmd.Parameters.Add("@NgayNhap", SqlDbType.Date).Value = ngayNhap.Date;

                        cmd.Parameters.AddWithValue(
                            "@GhiChu",
                            string.IsNullOrWhiteSpace(txtGhichu.Text)
                                ? (object)DBNull.Value
                                : txtGhichu.Text.Trim());

                        // 10. Thực thi câu lệnh
                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show(
                                tim == 1
                                    ? "Thêm cơ sở vật chất thành công!"
                                    : "Cập nhật cơ sở vật chất thành công!");

                            // Tải lại bảng
                            loadData();

                            // Xóa dữ liệu và trở về trạng thái ban đầu
                            clearForm();
                            tim = 0;
                            chon = "";
                            onOff(false);
                        }
                        else
                        {
                            MessageBox.Show(
                                "Không tìm thấy dữ liệu cần cập nhật!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            clearForm();
            tim = 0;
            chon = "";
            onOff(false);
        }

        private void btnLoadtable_Click(object sender, EventArgs e)
        {
            loadData();
            clearForm();
            txtTimkiem.Clear();
        }
        private void timkiem()
        {
            string sql = @"
        SELECT
            c.Ma,
            c.Ten,
            l.TenLoai AS Loai,
            c.PhongKhuVuc,
            c.SoLuong,
            c.TinhTrang,
            c.NgayNhap,
            c.GhiChu
        FROM cosovatchat c
        INNER JOIN LoaiCoSoVatChat l
            ON c.MaLoai = l.MaLoai
        WHERE c.Ten LIKE @TuKhoa
           OR l.TenLoai LIKE @TuKhoa
           OR c.PhongKhuVuc LIKE @TuKhoa
        ORDER BY c.Ma ASC;
";
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@TuKhoa",
                            "%" + txtTimkiem.Text.Trim() + "%"
                        );

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvCosovatchat.DataSource = dt;

                        if (dgvCosovatchat.Columns.Contains("NgayNhap"))
                        {
                            dgvCosovatchat.Columns["NgayNhap"]
                                .DefaultCellStyle.Format = "yyyy-MM-dd";
                        }

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            timkiem();
        }

        private void btnThemloai_Click(object sender, EventArgs e)
        {
            if (vaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền quản lý loại!");
                return;
            }

            using (LoaiCoSoVatChat loaics = new LoaiCoSoVatChat())
            {
                loaics.ShowDialog();
            }

            // Tải lại danh sách loại sau khi đóng form
            loadLoai();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void btnnewuser_Click(object sender, EventArgs e)
        {
            if (vaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền quản lý tài khoản!");
                return;
            }

            using (FrmTaikhoan f = new FrmTaikhoan(vaiTro, vaitrodangnhaptk))
            {
                f.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (Themexcel form = new Themexcel())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadData();
                    clearForm();

                    MessageBox.Show("Bảng cơ sở vật chất đã được cập nhật!");
                }
            }
        }

        private void btnDongmain_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(

                "Bạn có muốn đóng chương trình không",
                "Xác nhận đóng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question

                );
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void flpMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBrand_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (dgvCosovatchat.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất ra Excel!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Mở hộp thoại chọn nơi lưu file
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Chọn nơi lưu file Excel";
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "DanhSachCoSoVatChat_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".xlsx";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("CoSoVatChat");

                        // Lấy danh sách các cột đang hiển thị trên bảng (bỏ qua cột ẩn như MaLoai)
                        var visibleCols = dgvCosovatchat.Columns
                            .Cast<DataGridViewColumn>()
                            .Where(c => c.Visible)
                            .OrderBy(c => c.DisplayIndex)
                            .ToList();

                        int tongSoCot = visibleCols.Count;

                        // 3. Tạo dòng tiêu đề lớn ở trên cùng
                        ws.Cell(1, 1).Value = "DANH SÁCH CƠ SỞ VẬT CHẤT";
                        ws.Range(1, 1, 1, tongSoCot).Merge();
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 15;
                        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(2, 1).Value = "Ngày xuất báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                        ws.Range(2, 1, 2, tongSoCot).Merge();
                        ws.Cell(2, 1).Style.Font.Italic = true;
                        ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // 4. Ghi tiêu đề các cột (dòng 4)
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

                        // 5. Ghi từng dòng dữ liệu từ DataGridView sang Excel (từ dòng 5)
                        int dongHienTai = dongHeader + 1;
                        foreach (DataGridViewRow row in dgvCosovatchat.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int c = 0; c < tongSoCot; c++)
                            {
                                object giaTri = row.Cells[visibleCols[c].Index].Value;
                                var cell = ws.Cell(dongHienTai, c + 1);

                                if (giaTri == null || giaTri == DBNull.Value)
                                {
                                    cell.Value = "";
                                }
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
                                {
                                    cell.Value = giaTri.ToString();
                                }
                            }
                            dongHienTai++;
                        }

                        // 6. Kẻ khung viền bảng và tự động căn độ rộng cột
                        var vungBang = ws.Range(dongHeader, 1, dongHienTai - 1, tongSoCot);
                        vungBang.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        vungBang.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                        ws.Columns().AdjustToContents();

                        // Lưu file
                        workbook.SaveAs(sfd.FileName);
                    }

                    // 7. Hỏi người dùng có muốn mở file vừa xuất không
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


        private void KiemTraThongBaoQuenMatKhau(bool hienHopThoai)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sql = "SELECT COUNT(*) FROM YeuCauQuenMatKhau WHERE TrangThai = N'Chờ duyệt'";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int soYeuCau = Convert.ToInt32(cmd.ExecuteScalar());
                        if (soYeuCau > 0)
                        {
                            btnPheDuyetMK.Text = $"🔔   Phê duyệt MK ({soYeuCau})";
                            btnPheDuyetMK.BackColor = Color.FromArgb(180, 83, 9);

                            if (hienHopThoai && MessageBox.Show(
                                $"Có {soYeuCau} yêu cầu quên mật khẩu từ User đang chờ phê duyệt.\nBạn có muốn mở danh sách phê duyệt ngay bây giờ không?",
                                "Thông báo yêu cầu mật khẩu",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Information) == DialogResult.Yes)
                            {
                                using (FrmPheDuyetMatKhau f = new FrmPheDuyetMatKhau())
                                {
                                    f.ShowDialog();
                                }
                                KiemTraThongBaoQuenMatKhau(false);
                            }
                        }
                        else
                        {
                            btnPheDuyetMK.Text = "🔔   Phê duyệt MK";
                            btnPheDuyetMK.BackColor = Color.FromArgb(20, 38, 60);
                        }
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu chưa tạo bảng YeuCauQuenMatKhau
            }
        }

        private void btnPheDuyetMK_Click(object sender, EventArgs e)
        {
            if (vaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!");
                return;
            }

            using (FrmPheDuyetMatKhau f = new FrmPheDuyetMatKhau())
            {
                f.ShowDialog();
            }

            KiemTraThongBaoQuenMatKhau(false);
        }

        private void btnPheDuyetMK_Click_1(object sender, EventArgs e)
        {

        }
        private void KiemTraThongBaoBaoHong(bool hienHopThoai)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sql = "SELECT COUNT(*) FROM BaoCaoHuHong WHERE TrangThaiXuLy = N'Chờ xử lý'";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int soBaoCao = Convert.ToInt32(cmd.ExecuteScalar());
                        if (soBaoCao > 0)
                        {
                            btnTrangThai.Text = $"🛠   QL Trạng thái ({soBaoCao})";
                            btnTrangThai.BackColor = Color.FromArgb(180, 83, 9);

                            if (hienHopThoai && MessageBox.Show(
                                $"Có {soBaoCao} báo cáo hư hỏng cơ sở vật chất đang chờ xử lý.\nBạn có muốn mở danh sách để kiểm tra ngay không?",
                                "Thông báo báo hỏng CSVC",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
                            {
                                using (FrmTrangthai f = new FrmTrangthai(vaiTro, vaitrodangnhaptk, chon))
                                {
                                    f.ShowDialog();
                                }
                                loadData();
                                KiemTraThongBaoBaoHong(false);
                            }
                        }
                        else
                        {
                            btnTrangThai.Text = "🛠   Quản lý trạng thái";
                            btnTrangThai.BackColor = Color.FromArgb(20, 38, 60);
                        }
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu chưa tạo bảng BaoCaoHuHong
            }
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            using (FrmTrangthai f = new FrmTrangthai(vaiTro, vaitrodangnhaptk, chon))
            {
                f.ShowDialog();
            }

            // Tải lại bảng chính để cập nhật ngay tình trạng Hỏng / Đang sửa chữa / Đang sử dụng
            loadData();

            if (vaiTro == "Admin")
                KiemTraThongBaoBaoHong(false);
        }
    }

}
