using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    public partial class FrmTrangthai : Form
    {
        private readonly string vaiTro;
        private readonly string tenDangNhap;
        private readonly string maCSVCBanDau;

        private string maCSVCChon = "";
        private string nguoiBaoChon = "";
        private string trangThaiChon = "";
        private DataTable dtCSVC = new DataTable();

        public FrmTrangthai(string vaiTroDangNhap, string userDangNhap, string maCSVCSelected = "")
        {
            InitializeComponent();
            vaiTro = vaiTroDangNhap;
            tenDangNhap = userDangNhap;
            maCSVCBanDau = maCSVCSelected;

            PhanQuyenGiaoDien();
            LoadComboBoxCSVC();
            LoadDanhSachTrangThai();
        }

        // 1. PHÂN QUYỀN GIAO DIỆN THEO VAI TRÒ
        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = (vaiTro == "Admin");

            // Nút bấm bên trái
            btnGuiBaoCao.Visible = !laAdmin;
            btnHuyBaoCao.Visible = !laAdmin;
            btnCapNhatTrangThai.Visible = laAdmin;

            // Ô nhập liệu bên dưới
            cboCSVC.Enabled = !laAdmin;
            nudSoLuongHong.Enabled = !laAdmin;
            txtMoTa.ReadOnly = laAdmin;

            cboTrangThaiMoi.Enabled = laAdmin;
            txtGhiChuAdmin.ReadOnly = !laAdmin;

            if (laAdmin)
            {
                lblBanner.Text = "QUẢN LÝ TRẠNG THÁI & SỬA CHỮA CƠ SỞ VẬT CHẤT";
                lblDetail.Text = "Cập nhật trạng thái thiết bị đang chọn";
                lblHuongDan.Text = "Chọn thiết bị bên dưới -> Chọn trạng thái mới -> Bấm 'Cập nhật trạng thái'.";
            }
            else
            {
                lblBanner.Text = "BÁO CÁO HƯ HỎNG & THEO DÕI TRẠNG THÁI";
                lblDetail.Text = "Gửi báo cáo hư hỏng mới lên Admin";
                lblHuongDan.Text = "Chọn thiết bị hỏng, nhập mô tả sự cố rồi bấm 'Gửi báo cáo hỏng'.";
                txtGhiChuAdmin.PlaceholderText = "Chỉ Admin mới có quyền nhập phản hồi...";
            }
        }

        // 2. TẢI DỮ LIỆU
        private void LoadComboBoxCSVC()
        {
            // User chỉ báo hỏng được các thiết bị chưa thanh lý
            string dieuKien = (vaiTro == "Admin")
                ? ""
                : "WHERE ISNULL(TinhTrang, N'') <> N'Thanh lý'";

            string sql = $@"
                SELECT 
                    Ma, Ten, SoLuong, ISNULL(TinhTrang, N'Đang sử dụng') AS TinhTrang,
                    Ten + N' - ' + ISNULL(PhongKhuVuc, N'Chưa rõ') + N' (SL: ' + CAST(SoLuong AS NVARCHAR(10)) + N')' AS HienThi
                FROM CoSoVatChat
                {dieuKien}
                ORDER BY Ten ASC";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    dtCSVC = new DataTable();
                    da.Fill(dtCSVC);
                    cboCSVC.DataSource = dtCSVC;
                    cboCSVC.DisplayMember = "HienThi";
                    cboCSVC.ValueMember = "Ma";
                }
            }

            if (!string.IsNullOrEmpty(maCSVCBanDau))
                cboCSVC.SelectedValue = maCSVCBanDau;
            else if (cboCSVC.Items.Count > 0)
                cboCSVC.SelectedIndex = 0;
        }

        private void LoadDanhSachTrangThai()
        {
            string trangThaiLoc = cboLocTrangThai.SelectedItem?.ToString() ?? "Tất cả";

            // Lấy tất cả thiết bị đang ở trạng thái: Hỏng, Cần sửa chữa, Đang sửa chữa, Thanh lý
            // Kèm thông tin báo hỏng mới nhất của User (nếu có)
            string sql = @"
                SELECT 
                    c.Ma AS MaCSVC,
                    c.Ten AS TenCSVC,
                    ISNULL(c.PhongKhuVuc, N'Chưa rõ') AS PhongKhuVuc,
                    c.TinhTrang,
                    ISNULL(bc.SoLuongHong, c.SoLuong) AS SoLuongHong,
                    ISNULL(bc.MoTaSuCo, ISNULL(c.GhiChu, N'')) AS MoTaSuCo,
                    ISNULL(bc.NguoiBaoCao, N'Admin') AS NguoiBaoCao,
                    bc.GhiChuAdmin
                FROM CoSoVatChat c
                OUTER APPLY (
                    SELECT TOP 1 SoLuongHong, MoTaSuCo, NguoiBaoCao, GhiChuAdmin
                    FROM BaoCaoHuHong b
                    WHERE b.MaCSVC = c.Ma
                      AND b.TrangThaiXuLy IN (N'Chờ xử lý', N'Đang sửa chữa')
                    ORDER BY b.NgayBaoCao DESC
                ) bc
                WHERE c.TinhTrang IN (N'Hỏng', N'Cần sửa chữa', N'Đang sửa chữa', N'Thanh lý')
                  AND (@Loc = N'Tất cả' OR c.TinhTrang = @Loc)
                ORDER BY 
                    CASE c.TinhTrang
                        WHEN N'Hỏng' THEN 1
                        WHEN N'Cần sửa chữa' THEN 2
                        WHEN N'Đang sửa chữa' THEN 3
                        WHEN N'Thanh lý' THEN 4
                        ELSE 5
                    END, c.Ten ASC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Loc", trangThaiLoc);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvTrangThai.AutoGenerateColumns = false;
                            dgvTrangThai.DataSource = dt;
                        }
                    }
                }

                ToMauDongTheoTrangThai();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void ToMauDongTheoTrangThai()
        {
            foreach (DataGridViewRow row in dgvTrangThai.Rows)
            {
                string tt = row.Cells["colTrangThai"].Value?.ToString() ?? "";
                if (tt == "Hỏng" || tt == "Cần sửa chữa")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195); // Vàng nhạt
                else if (tt == "Đang sửa chữa")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254); // Xanh dương nhạt
                else if (tt == "Thanh lý")
                    row.DefaultCellStyle.BackColor = Color.MistyRose; // Đỏ nhạt
            }
        }

        private void LamMoiForm()
        {
            maCSVCChon = "";
            nguoiBaoChon = "";
            trangThaiChon = "";
            dgvTrangThai.ClearSelection();

            txtMoTa.Clear();
            txtGhiChuAdmin.Clear();
            nudSoLuongHong.Value = 1;

            if (vaiTro == "Admin")
            {
                cboCSVC.SelectedIndex = -1;
                cboTrangThaiMoi.SelectedIndex = 0; // Mặc định 'Đang sửa chữa'
            }
        }

        private void cboCSVC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCSVC.SelectedItem is DataRowView drv)
            {
                int soLuong = Convert.ToInt32(drv["SoLuong"]);
                nudSoLuongHong.Maximum = soLuong > 0 ? soLuong : 1;
                if (nudSoLuongHong.Value > nudSoLuongHong.Maximum)
                    nudSoLuongHong.Value = nudSoLuongHong.Maximum;
            }
        }

        private void dgvTrangThai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTrangThai.Rows[e.RowIndex];
            maCSVCChon = row.Cells["colMaCSVC"].Value?.ToString() ?? "";
            trangThaiChon = row.Cells["colTrangThai"].Value?.ToString() ?? "";
            nguoiBaoChon = row.Cells["colNguoiBao"].Value?.ToString() ?? "";

            cboCSVC.SelectedValue = maCSVCChon;

            if (int.TryParse(row.Cells["colSoLuongHong"].Value?.ToString(), out int sl) && sl >= 1)
            {
                if (sl > nudSoLuongHong.Maximum) nudSoLuongHong.Maximum = sl;
                nudSoLuongHong.Value = sl;
            }

            txtMoTa.Text = row.Cells["colMoTa"].Value?.ToString() ?? "";
            txtGhiChuAdmin.Text = row.Cells["colGhiChuAdmin"].Value?.ToString() ?? "";

            // Gợi ý sẵn trạng thái tiếp theo hợp lý cho Admin
            if (vaiTro == "Admin")
            {
                cboTrangThaiMoi.SelectedItem = (trangThaiChon == "Đang sửa chữa")
                    ? "Đang sử dụng"
                    : "Đang sửa chữa";
            }
        }

        // 3. CHỨC NĂNG CỦA USER: GỬI & HỦY BÁO CÁO HỎNG
        private void btnGuiBaoCao_Click(object sender, EventArgs e)
        {
            if (!(cboCSVC.SelectedItem is DataRowView drv))
            {
                MessageBox.Show("Vui lòng chọn thiết bị bị hỏng!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả sự cố hư hỏng!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoTa.Focus();
                return;
            }

            string maCSVC = drv["Ma"].ToString();
            string tenCSVC = drv["Ten"].ToString();
            int slHong = (int)nudSoLuongHong.Value;
            string moTa = txtMoTa.Text.Trim();

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    // Ghi phiếu báo hỏng & đổi trạng thái thiết bị sang 'Hỏng'
                    string sql = @"
                        INSERT INTO BaoCaoHuHong (MaCSVC, TenCSVC, PhongKhuVuc, SoLuongHong, MoTaSuCo, NguoiBaoCao, TrangThaiXuLy)
                        SELECT Ma, Ten, PhongKhuVuc, @SLHong, @MoTa, @NguoiBao, N'Chờ xử lý'
                        FROM CoSoVatChat WHERE Ma = @MaCSVC;

                        UPDATE CoSoVatChat SET TinhTrang = N'Hỏng' WHERE Ma = @MaCSVC;";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaCSVC", maCSVC);
                        cmd.Parameters.AddWithValue("@SLHong", slHong);
                        cmd.Parameters.AddWithValue("@MoTa", moTa);
                        cmd.Parameters.AddWithValue("@NguoiBao", tenDangNhap);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Đã báo hỏng '{tenCSVC}' lên Admin thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadComboBoxCSVC();
                LoadDanhSachTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi báo cáo: " + ex.Message);
            }
        }

        private void btnHuyBaoCao_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maCSVCChon))
            {
                MessageBox.Show("Vui lòng chọn thiết bị bạn đã báo hỏng trong bảng!");
                return;
            }

            if (nguoiBaoChon != tenDangNhap || trangThaiChon != "Hỏng")
            {
                MessageBox.Show("Bạn chỉ có thể hủy báo cáo do chính mình gửi khi Admin chưa sửa chữa!");
                return;
            }

            if (MessageBox.Show("Bạn muốn hủy báo cáo hỏng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string sql = @"
                        DELETE FROM BaoCaoHuHong
                        WHERE MaCSVC = @MaCSVC AND NguoiBaoCao = @NguoiBao AND TrangThaiXuLy = N'Chờ xử lý';

                        IF NOT EXISTS (SELECT 1 FROM BaoCaoHuHong WHERE MaCSVC = @MaCSVC AND TrangThaiXuLy IN (N'Chờ xử lý', N'Đang sửa chữa'))
                            UPDATE CoSoVatChat SET TinhTrang = N'Đang sử dụng' WHERE Ma = @MaCSVC;";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                        cmd.Parameters.AddWithValue("@NguoiBao", tenDangNhap);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã hủy báo cáo thành công!");
                LoadComboBoxCSVC();
                LoadDanhSachTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy báo cáo: " + ex.Message);
            }
        }

        // 4. CHỨC NĂNG CỦA ADMIN: CẬP NHẬT TRẠNG THÁI (1 NÚT DUY NHẤT)
        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maCSVCChon))
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trong bảng để cập nhật!");
                return;
            }

            if (cboTrangThaiMoi.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái mới!");
                return;
            }

            string trangThaiMoi = cboTrangThaiMoi.SelectedItem.ToString();
            string ghiChuAdmin = txtGhiChuAdmin.Text.Trim();

            // Nếu đã sửa xong ('Đang sử dụng') hoặc 'Thanh lý' -> đóng phiếu báo hỏng thành 'Đã xử lý'
            string trangThaiPhieu = (trangThaiMoi == "Đang sử dụng" || trangThaiMoi == "Thanh lý")
                ? "Đã xử lý"
                : trangThaiMoi;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string sql = @"
                        UPDATE CoSoVatChat 
                        SET TinhTrang = @TrangThaiMoi 
                        WHERE Ma = @MaCSVC;

                        UPDATE BaoCaoHuHong
                        SET TrangThaiXuLy = @TrangThaiPhieu,
                            GhiChuAdmin = CASE WHEN @GhiChu = N'' THEN GhiChuAdmin ELSE @GhiChu END,
                            NgayCapNhat = GETDATE()
                        WHERE MaCSVC = @MaCSVC
                          AND TrangThaiXuLy IN (N'Chờ xử lý', N'Đang sửa chữa');";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TrangThaiMoi", trangThaiMoi);
                        cmd.Parameters.AddWithValue("@TrangThaiPhieu", trangThaiPhieu);
                        cmd.Parameters.AddWithValue("@GhiChu", ghiChuAdmin);
                        cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Đã cập nhật trạng thái sang '{trangThaiMoi}'!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadComboBoxCSVC();
                LoadDanhSachTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật trạng thái: " + ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadComboBoxCSVC();
            LoadDanhSachTrangThai();
        }
    }
}