using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    public partial class FrmTrangthai : Form
    {
        #region 1. Khai báo biến & Khởi tạo

        private readonly string vaiTro;
        private readonly string tenDangNhap;
        private readonly string maCSVCBanDau;

        private string maCSVCChon = "";
        private string tenCSVCChon = "";
        private string loaiCSVCChon = "";
        private string phongCSVCChon = "";
        private string tinhTrangCSVCChon = "";
        private int soLuongHienCoChon = 0;

        private string nguoiBaoChon = "";
        private string trangThaiChon = "";
        private string trangThaiXuLyChon = "";

        private bool dangKhoiTao = true;
        private bool dangNapComboCSVC = false;
        private bool dangCheDoXemBaoCao = false;

        public FrmTrangthai(string vaiTroDangNhap, string userDangNhap, string maCSVCSelected = "")
        {
            InitializeComponent();

            vaiTro = vaiTroDangNhap?.Trim() ?? "";
            tenDangNhap = userDangNhap?.Trim() ?? "";
            maCSVCBanDau = maCSVCSelected?.Trim() ?? "";

            dgvTrangThai.DataBindingComplete += (s, e) => ToMauDongTheoTrangThai();

            PhanQuyenGiaoDien();

            if (cboLocTrangThai.Items.Count > 0)
                cboLocTrangThai.SelectedIndex = 0;

            dangKhoiTao = false;
            TaiLaiToanBo();

            if (!string.IsNullOrEmpty(maCSVCBanDau))
                XuLyThietBiBanDau(maCSVCBanDau);
        }

        private bool LaAdmin => string.Equals(vaiTro, "Admin", StringComparison.OrdinalIgnoreCase);

        private static bool LaTrangThaiDangSuDung(string tinhTrang)
        {
            string tt = tinhTrang?.Trim() ?? "";
            return string.IsNullOrEmpty(tt) ||
                   string.Equals(tt, "Đang sử dụng", StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region 2. Chế độ nhúng vào FrmAdmin

        public void CheDoNhung(Action khiQuayLai)
        {
            // 1. Ẩn sidebar trái của form con
            pnlSidebar.Visible = false;

            // 2. Đưa 5 nút chức năng xuống thanh nút ở dưới cùng panelDetail
            var flpActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 46,
                Padding = new Padding(0, 6, 0, 0)
            };

            flpActions.Controls.Add(btnTaiLai);
            flpActions.Controls.Add(btnCapNhatTrangThai);
            flpActions.Controls.Add(btnHuyBaoCao);
            flpActions.Controls.Add(btnGuiBaoCao);
            flpActions.Controls.Add(btnBaoCaoMoi);

            foreach (Button btn in new[] { btnBaoCaoMoi, btnGuiBaoCao, btnHuyBaoCao, btnCapNhatTrangThai, btnTaiLai })
            {
                btn.Height = 36;
                btn.AutoSize = true;
                btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                btn.MinimumSize = new Size(125, 36);
                btn.Padding = new Padding(10, 0, 12, 0);
                btn.Margin = new Padding(10, 0, 0, 0);
            }

            panelDetail.Height = 265;
            panelDetail.Controls.Add(flpActions);

            // 3. Tạo nút "Quay lại CSVC" đặt ở góc trên bên phải tiêu đề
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

            panelBanner.Padding = new Padding(12);
            panelBanner.Controls.Add(btnQuayLai);
        }

        #endregion

        #region 3. Phân quyền & Trạng thái giao diện

        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = LaAdmin;

            btnBaoCaoMoi.Visible = !laAdmin;
            btnGuiBaoCao.Visible = !laAdmin;
            btnHuyBaoCao.Visible = !laAdmin;
            btnCapNhatTrangThai.Visible = laAdmin;

            cboLocTrangThai.Items.Clear();
            cboTrangThaiMoi.Items.Clear();

            if (laAdmin)
            {
                cboChonCSVC.Visible = false;
                txtCSVC.Visible = true;

                nudSoLuongHong.Enabled = false;
                txtMoTa.ReadOnly = true;
                cboTrangThaiMoi.Enabled = true;
                txtGhiChuAdmin.ReadOnly = false;

                cboLocTrangThai.Items.AddRange(new object[]
                {
                    "Tất cả", "Đang sử dụng", "Hỏng", "Cần sửa chữa", "Đang sửa chữa", "Thanh lý"
                });

                lblTrangThaiMoi.Text = "Trạng thái mới";
                cboTrangThaiMoi.Items.AddRange(new object[]
                {
                    "Đang sửa chữa", "Đang sử dụng", "Cần sửa chữa", "Hỏng", "Thanh lý"
                });

                lblBanner.Text = "QUẢN LÝ TRẠNG THÁI & SỬA CHỮA CƠ SỞ VẬT CHẤT";
                lblDetail.Text = "Cập nhật trạng thái thiết bị đang chọn";
                lblHuongDan.Text = "Chọn thiết bị bên dưới -> Chọn trạng thái mới -> Bấm 'Cập nhật trạng thái'.";
            }
            else
            {
                cboChonCSVC.Visible = true;
                txtCSVC.Visible = false;

                nudSoLuongHong.Enabled = true;
                txtMoTa.ReadOnly = false;
                cboTrangThaiMoi.Enabled = true;
                txtGhiChuAdmin.ReadOnly = true;

                cboLocTrangThai.Items.AddRange(new object[]
                {
                    "Tất cả", "Đang sử dụng", "Báo cáo của tôi", "Hỏng", "Cần sửa chữa", "Đang sửa chữa", "Thanh lý"
                });

                lblTrangThaiMoi.Text = "Tình trạng báo cáo";
                cboTrangThaiMoi.Items.AddRange(new object[] { "Hỏng", "Cần sửa chữa" });
                cboTrangThaiMoi.SelectedIndex = 0;

                lblBanner.Text = "BÁO CÁO HƯ HỎNG & THEO DÕI TRẠNG THÁI";
                lblDetail.Text = "Gửi báo cáo hư hỏng mới lên Admin";
                lblHuongDan.Text = "Chọn thiết bị ở ô 'Thiết bị' hoặc click dòng 'Đang sử dụng' trên bảng -> Nhập mô tả -> Bấm 'Gửi báo cáo hỏng'.";
                txtGhiChuAdmin.PlaceholderText = "Chỉ Admin mới có quyền nhập phản hồi...";
            }
        }

        private void LamMoiForm()
        {
            maCSVCChon = "";
            tenCSVCChon = "";
            loaiCSVCChon = "";
            phongCSVCChon = "";
            tinhTrangCSVCChon = "";
            soLuongHienCoChon = 0;

            nguoiBaoChon = "";
            trangThaiChon = "";
            trangThaiXuLyChon = "";
            dgvTrangThai.ClearSelection();

            txtCSVC.Clear();
            txtMoTa.Clear();
            txtGhiChuAdmin.Clear();
            nudSoLuongHong.Maximum = 10000;
            nudSoLuongHong.Value = 1;

            if (cboTrangThaiMoi.Items.Count > 0)
                cboTrangThaiMoi.SelectedIndex = 0;
        }

        private void ChuyenSangCheDoTaoBaoCao()
        {
            if (LaAdmin) return;

            dangCheDoXemBaoCao = false;
            LamMoiForm();

            cboChonCSVC.Visible = true;
            txtCSVC.Visible = false;

            if (cboChonCSVC.Items.Count > 0)
            {
                dangNapComboCSVC = true;
                cboChonCSVC.SelectedIndex = 0;
                dangNapComboCSVC = false;
            }

            nudSoLuongHong.Enabled = true;
            txtMoTa.ReadOnly = false;
            cboTrangThaiMoi.Enabled = true;
            if (cboTrangThaiMoi.Items.Count > 0)
                cboTrangThaiMoi.SelectedIndex = 0;

            lblDetail.Text = "Gửi báo cáo hư hỏng mới lên Admin";
            CapNhatTrangThaiNutUser();
        }

        private void ChuyenSangCheDoXemBaoCao()
        {
            if (LaAdmin) return;

            dangCheDoXemBaoCao = true;
            cboChonCSVC.Visible = false;
            txtCSVC.Visible = true;

            nudSoLuongHong.Enabled = false;
            txtMoTa.ReadOnly = true;
            cboTrangThaiMoi.Enabled = false;

            lblDetail.Text = "Đang xem báo cáo hiện có (bấm '➕ Báo cáo mới' để gửi báo cáo thiết bị khác)";
            CapNhatTrangThaiNutUser();
        }

        private void CapNhatTrangThaiNutUser()
        {
            if (LaAdmin) return;

            bool choPhepGui = !dangCheDoXemBaoCao;
            btnGuiBaoCao.Enabled = choPhepGui;
            btnGuiBaoCao.BackColor = choPhepGui
                ? Color.FromArgb(217, 119, 6)
                : Color.FromArgb(148, 163, 184);

            bool dungNguoiBao = string.Equals(nguoiBaoChon.Trim(), tenDangNhap, StringComparison.OrdinalIgnoreCase);
            bool dangChoXuLy = string.Equals(trangThaiXuLyChon.Trim(), "Chờ xử lý", StringComparison.OrdinalIgnoreCase);
            bool choPhepHuy = dangCheDoXemBaoCao && !string.IsNullOrEmpty(maCSVCChon) && dungNguoiBao && dangChoXuLy;

            btnHuyBaoCao.Enabled = choPhepHuy;
            btnHuyBaoCao.ForeColor = choPhepHuy ? Color.White : Color.FromArgb(148, 163, 184);
        }

        #endregion

        #region 4. Tải dữ liệu & Chọn dòng

        private void TaiLaiToanBo()
        {
            LoadDanhSachTrangThai();
            if (!LaAdmin)
            {
                LoadDanhSachThietBiBaoCao();
                ChuyenSangCheDoTaoBaoCao();
            }
        }

        private void LoadDanhSachTrangThai()
        {
            string trangThaiLoc = cboLocTrangThai.SelectedItem?.ToString() ?? "Tất cả";

            string sql = @"
                SELECT 
                    c.Ma AS MaCSVC,
                    c.Ten AS TenCSVC,
                    ISNULL(l.TenLoai, N'Chưa phân loại') AS TenLoai,
                    ISNULL(c.PhongKhuVuc, N'Chưa rõ') AS PhongKhuVuc,
                    ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') AS TinhTrang,
                    CASE 
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Đang sử dụng' THEN 0
                        ELSE ISNULL(bc.SoLuongHong, ISNULL(c.SoLuong, 1))
                    END AS SoLuongHong,
                    CASE 
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Đang sử dụng' THEN N''
                        ELSE ISNULL(bc.MoTaSuCo, ISNULL(c.GhiChu, N''))
                    END AS MoTaSuCo,
                    CASE 
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Đang sử dụng' THEN N''
                        ELSE ISNULL(bc.NguoiBaoCao, N'Admin')
                    END AS NguoiBaoCao,
                    ISNULL(bc.GhiChuAdmin, N'') AS GhiChuAdmin,
                    ISNULL(bc.TrangThaiXuLy, N'') AS TrangThaiXuLy
                FROM CoSoVatChat c
                LEFT JOIN LoaiCoSoVatChat l 
                    ON LTRIM(RTRIM(c.MaLoai)) = LTRIM(RTRIM(l.MaLoai))
                OUTER APPLY (
                    SELECT TOP 1 SoLuongHong, MoTaSuCo, NguoiBaoCao, GhiChuAdmin, TrangThaiXuLy
                    FROM BaoCaoHuHong b
                    WHERE b.MaCSVC = c.Ma
                      AND b.TrangThaiXuLy IN (N'Chờ xử lý', N'Cần sửa chữa', N'Đang sửa chữa')
                    ORDER BY b.NgayBaoCao DESC
                ) bc
                WHERE (
                    (@Loc = N'Tất cả' AND @LaAdmin = 1 AND ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') IN (N'Hỏng', N'Cần sửa chữa', N'Đang sửa chữa', N'Thanh lý'))
                    OR (@Loc = N'Tất cả' AND @LaAdmin = 0)
                    OR (@Loc = N'Báo cáo của tôi' AND LOWER(LTRIM(RTRIM(ISNULL(bc.NguoiBaoCao, N'')))) = LOWER(@NguoiDung))
                    OR (@Loc NOT IN (N'Tất cả', N'Báo cáo của tôi') AND ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = @Loc)
                )
                ORDER BY 
                    CASE
                        WHEN @LaAdmin = 0 AND LOWER(LTRIM(RTRIM(ISNULL(bc.NguoiBaoCao, N'')))) = LOWER(@NguoiDung) THEN 0
                        WHEN @LaAdmin = 0 AND ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Đang sử dụng' THEN 1
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Hỏng' THEN 2
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Cần sửa chữa' THEN 3
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Đang sửa chữa' THEN 4
                        WHEN ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Thanh lý' THEN 5
                        ELSE 6
                    END, c.Ten ASC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Loc", trangThaiLoc);
                        cmd.Parameters.AddWithValue("@LaAdmin", LaAdmin ? 1 : 0);
                        cmd.Parameters.AddWithValue("@NguoiDung", tenDangNhap);

                        using (var da = new SqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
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
                MessageBox.Show("Lỗi tải dữ liệu trạng thái: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachThietBiBaoCao()
        {
            if (LaAdmin) return;

            string sql = @"
                SELECT 
                    c.Ma,
                    c.Ma + N' - ' + c.Ten + N' (' + ISNULL(l.TenLoai, N'Chưa phân loại') + N' - ' + ISNULL(c.PhongKhuVuc, N'Chưa rõ') + N')' AS HienThi
                FROM CoSoVatChat c
                LEFT JOIN LoaiCoSoVatChat l 
                    ON LTRIM(RTRIM(c.MaLoai)) = LTRIM(RTRIM(l.MaLoai))
                WHERE ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') = N'Đang sử dụng'
                  AND ISNULL(c.SoLuong, 0) > 0
                  AND NOT EXISTS (
                      SELECT 1 FROM BaoCaoHuHong b
                      WHERE b.MaCSVC = c.Ma
                        AND b.TrangThaiXuLy IN (N'Chờ xử lý', N'Cần sửa chữa', N'Đang sửa chữa')
                  )
                ORDER BY c.Ten ASC";

            try
            {
                var dt = new DataTable();
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (var da = new SqlDataAdapter(sql, conn))
                    {
                        da.Fill(dt);
                    }
                }

                DataRow rowMacDinh = dt.NewRow();
                rowMacDinh["Ma"] = "";
                rowMacDinh["HienThi"] = dt.Rows.Count > 0
                    ? "-- Chọn thiết bị đang sử dụng để báo cáo --"
                    : "-- Hiện không có thiết bị 'Đang sử dụng' --";
                dt.Rows.InsertAt(rowMacDinh, 0);

                dangNapComboCSVC = true;
                cboChonCSVC.DisplayMember = "HienThi";
                cboChonCSVC.ValueMember = "Ma";
                cboChonCSVC.DataSource = dt;
                cboChonCSVC.SelectedIndex = 0;
                dangNapComboCSVC = false;
            }
            catch (Exception ex)
            {
                dangNapComboCSVC = false;
                MessageBox.Show("Lỗi tải danh sách thiết bị báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapThongTinThietBi(string maCSVC)
        {
            if (string.IsNullOrWhiteSpace(maCSVC)) return;

            string sql = @"
                SELECT 
                    c.Ma,
                    c.Ten,
                    ISNULL(l.TenLoai, N'Chưa phân loại') AS TenLoai,
                    ISNULL(c.PhongKhuVuc, N'Chưa rõ') AS PhongKhuVuc,
                    ISNULL(c.SoLuong, 0) AS SoLuong,
                    ISNULL(NULLIF(LTRIM(RTRIM(c.TinhTrang)), N''), N'Đang sử dụng') AS TinhTrang
                FROM CoSoVatChat c
                LEFT JOIN LoaiCoSoVatChat l 
                    ON LTRIM(RTRIM(c.MaLoai)) = LTRIM(RTRIM(l.MaLoai))
                WHERE c.Ma = @Ma";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ma", maCSVC);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                maCSVCChon = rd["Ma"].ToString()?.Trim() ?? "";
                                tenCSVCChon = rd["Ten"].ToString() ?? "";
                                loaiCSVCChon = rd["TenLoai"].ToString() ?? "";
                                phongCSVCChon = rd["PhongKhuVuc"].ToString() ?? "";
                                soLuongHienCoChon = Convert.ToInt32(rd["SoLuong"]);
                                tinhTrangCSVCChon = rd["TinhTrang"].ToString()?.Trim() ?? "Đang sử dụng";

                                txtCSVC.Text = $"{tenCSVCChon} - {loaiCSVCChon} - {phongCSVCChon}";

                                nudSoLuongHong.Maximum = soLuongHienCoChon > 0 ? soLuongHienCoChon : 1;
                                if (nudSoLuongHong.Value > nudSoLuongHong.Maximum)
                                    nudSoLuongHong.Value = nudSoLuongHong.Maximum;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin thiết bị: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToMauDongTheoTrangThai()
        {
            foreach (DataGridViewRow row in dgvTrangThai.Rows)
            {
                string tt = row.Cells["colTrangThai"].Value?.ToString()?.Trim() ?? "";
                if (tt == "Đang sử dụng")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                else if (tt == "Hỏng" || tt == "Cần sửa chữa")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                else if (tt == "Đang sửa chữa")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                else if (tt == "Thanh lý")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
            }
        }

        private void XuLyThietBiBanDau(string maCSVC)
        {
            NapThongTinThietBi(maCSVC);
            if (string.IsNullOrEmpty(maCSVCChon)) return;

            if (LaAdmin)
            {
                ChonDongTrenBangTheoMa(maCSVCChon);
                return;
            }

            if (LaTrangThaiDangSuDung(tinhTrangCSVCChon))
            {
                ChuyenSangCheDoTaoBaoCao();
                ChonThietBiTrongCombo(maCSVCChon);
                ChonDongTrenBangTheoMa(maCSVCChon);
                txtMoTa.Focus();
            }
            else if (!ChonDongTrenBangTheoMa(maCSVCChon))
            {
                ChuyenSangCheDoXemBaoCao();
            }
        }

        private bool ChonDongTrenBangTheoMa(string maCSVC)
        {
            foreach (DataGridViewRow row in dgvTrangThai.Rows)
            {
                string ma = row.Cells["colMaCSVC"].Value?.ToString() ?? "";
                if (string.Equals(ma, maCSVC, StringComparison.OrdinalIgnoreCase))
                {
                    row.Selected = true;
                    dgvTrangThai.CurrentCell = row.Cells["colMaCSVC"];
                    HienThiDongDangChon(row);
                    return true;
                }
            }
            return false;
        }

        private void ChonThietBiTrongCombo(string maCSVC)
        {
            if (cboChonCSVC.DataSource == null) return;

            dangNapComboCSVC = true;
            try
            {
                cboChonCSVC.SelectedValue = maCSVC;
                if (cboChonCSVC.SelectedIndex < 0 && cboChonCSVC.Items.Count > 0)
                    cboChonCSVC.SelectedIndex = 0;
            }
            finally
            {
                dangNapComboCSVC = false;
            }
        }

        private void GanSoLuongHongTuDong(DataGridViewRow row)
        {
            if (int.TryParse(row.Cells["colSoLuongHong"].Value?.ToString(), out int sl) && sl >= 1)
            {
                if (sl > nudSoLuongHong.Maximum) nudSoLuongHong.Maximum = sl;
                nudSoLuongHong.Value = sl;
            }
            else
            {
                nudSoLuongHong.Value = 1;
            }
        }

        private void dgvTrangThai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) HienThiDongDangChon(dgvTrangThai.Rows[e.RowIndex]);
        }

        private void HienThiDongDangChon(DataGridViewRow row)
        {
            string ma = row.Cells["colMaCSVC"].Value?.ToString()?.Trim() ?? "";
            trangThaiChon = row.Cells["colTrangThai"].Value?.ToString()?.Trim() ?? "";
            nguoiBaoChon = row.Cells["colNguoiBao"].Value?.ToString()?.Trim() ?? "";
            trangThaiXuLyChon = (row.DataBoundItem as DataRowView)?["TrangThaiXuLy"]?.ToString()?.Trim() ?? "";

            NapThongTinThietBi(ma);

            if (LaAdmin)
                HienThiDongChoAdmin(row);
            else
                HienThiDongChoUser(row);
        }

        private void HienThiDongChoUser(DataGridViewRow row)
        {
            if (LaTrangThaiDangSuDung(tinhTrangCSVCChon))
            {
                dangCheDoXemBaoCao = false;
                cboChonCSVC.Visible = true;
                txtCSVC.Visible = false;
                ChonThietBiTrongCombo(maCSVCChon);

                nudSoLuongHong.Enabled = true;
                nudSoLuongHong.Value = 1;
                txtMoTa.ReadOnly = false;
                txtMoTa.Clear();
                txtGhiChuAdmin.Clear();
                cboTrangThaiMoi.Enabled = true;
                if (cboTrangThaiMoi.Items.Count > 0)
                    cboTrangThaiMoi.SelectedIndex = 0;

                lblDetail.Text = $"Gửi báo cáo mới cho: {tenCSVCChon} ({phongCSVCChon})";
                CapNhatTrangThaiNutUser();
                txtMoTa.Focus();
                return;
            }

            GanSoLuongHongTuDong(row);
            txtMoTa.Text = row.Cells["colMoTa"].Value?.ToString() ?? "";
            txtGhiChuAdmin.Text = row.Cells["colGhiChuAdmin"].Value?.ToString() ?? "";
            if (cboTrangThaiMoi.Items.Contains(trangThaiChon))
                cboTrangThaiMoi.SelectedItem = trangThaiChon;

            ChuyenSangCheDoXemBaoCao();
        }

        private void HienThiDongChoAdmin(DataGridViewRow row)
        {
            GanSoLuongHongTuDong(row);
            txtMoTa.Text = row.Cells["colMoTa"].Value?.ToString() ?? "";
            txtGhiChuAdmin.Text = row.Cells["colGhiChuAdmin"].Value?.ToString() ?? "";

            cboTrangThaiMoi.SelectedItem = (trangThaiChon == "Đang sửa chữa")
                ? "Đang sử dụng"
                : "Đang sửa chữa";
        }

        #endregion

        #region 5. Chức năng của User (Gửi & Hủy báo cáo)

        private void cboChonCSVC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangKhoiTao || dangNapComboCSVC || LaAdmin) return;

            string ma = cboChonCSVC.SelectedValue?.ToString()?.Trim() ?? "";
            if (string.IsNullOrEmpty(ma))
            {
                maCSVCChon = "";
                tenCSVCChon = "";
                tinhTrangCSVCChon = "";
                soLuongHienCoChon = 0;
                nudSoLuongHong.Maximum = 10000;
                nudSoLuongHong.Value = 1;
                return;
            }

            NapThongTinThietBi(ma);
            nudSoLuongHong.Value = 1;
            txtMoTa.Focus();
        }

        private void btnBaoCaoMoi_Click(object sender, EventArgs e)
        {
            if (LaAdmin) return;
            LoadDanhSachThietBiBaoCao();
            ChuyenSangCheDoTaoBaoCao();
            cboChonCSVC.Focus();
        }

        private void btnGuiBaoCao_Click(object sender, EventArgs e)
        {
            if (LaAdmin) return;

            if (dangCheDoXemBaoCao)
            {
                MessageBox.Show("Bạn đang xem một báo cáo cũ. Hãy bấm '➕ Báo cáo mới' hoặc chọn thiết bị 'Đang sử dụng' để gửi báo cáo mới!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(maCSVCChon))
            {
                MessageBox.Show("Vui lòng chọn thiết bị ở ô 'Thiết bị' hoặc click vào một dòng 'Đang sử dụng' trên bảng!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChonCSVC.Focus();
                return;
            }

            if (!LaTrangThaiDangSuDung(tinhTrangCSVCChon))
            {
                MessageBox.Show($"Thiết bị '{tenCSVCChon}' hiện đang ở trạng thái '{tinhTrangCSVCChon}' nên không thể tạo thêm báo cáo mới!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (soLuongHienCoChon <= 0)
            {
                MessageBox.Show("Thiết bị này hiện có số lượng bằng 0 nên không thể báo hỏng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả sự cố hư hỏng!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoTa.Focus();
                return;
            }

            int slHong = (int)nudSoLuongHong.Value;
            string moTa = txtMoTa.Text.Trim();
            string trangThaiBaoCao = cboTrangThaiMoi.SelectedItem?.ToString() ?? "Hỏng";
            if (trangThaiBaoCao != "Hỏng" && trangThaiBaoCao != "Cần sửa chữa")
                trangThaiBaoCao = "Hỏng";

            string nguoiBao = string.IsNullOrWhiteSpace(tenDangNhap) ? "User" : tenDangNhap;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlCheck = @"
                                SELECT COUNT(*) FROM BaoCaoHuHong
                                WHERE MaCSVC = @MaCSVC
                                  AND TrangThaiXuLy IN (N'Chờ xử lý', N'Cần sửa chữa', N'Đang sửa chữa')";

                            using (var cmdCheck = new SqlCommand(sqlCheck, conn, tran))
                            {
                                cmdCheck.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                                if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                                {
                                    tran.Rollback();
                                    MessageBox.Show("Thiết bị này đã có báo cáo hư hỏng đang chờ xử lý!", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    TaiLaiToanBo();
                                    return;
                                }
                            }

                            string sql = @"
                                INSERT INTO BaoCaoHuHong (MaCSVC, TenCSVC, PhongKhuVuc, SoLuongHong, MoTaSuCo, NguoiBaoCao, TrangThaiXuLy)
                                SELECT Ma, Ten, PhongKhuVuc, @SLHong, @MoTa, @NguoiBao, N'Chờ xử lý'
                                FROM CoSoVatChat WHERE Ma = @MaCSVC;

                                UPDATE CoSoVatChat SET TinhTrang = @TrangThaiBaoCao WHERE Ma = @MaCSVC;";

                            using (var cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                                cmd.Parameters.AddWithValue("@SLHong", slHong);
                                cmd.Parameters.AddWithValue("@MoTa", moTa);
                                cmd.Parameters.AddWithValue("@NguoiBao", nguoiBao);
                                cmd.Parameters.AddWithValue("@TrangThaiBaoCao", trangThaiBaoCao);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show($"Đã gửi báo cáo '{trangThaiBaoCao}' cho thiết bị '{tenCSVCChon}' lên Admin thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiLaiToanBo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBaoCao_Click(object sender, EventArgs e)
        {
            if (LaAdmin) return;

            if (string.IsNullOrEmpty(maCSVCChon))
            {
                MessageBox.Show("Vui lòng chọn thiết bị bạn đã báo hỏng trong bảng!");
                return;
            }

            bool dungNguoiBao = string.Equals(nguoiBaoChon.Trim(), tenDangNhap, StringComparison.OrdinalIgnoreCase);
            bool dangChoXuLy = string.Equals(trangThaiXuLyChon.Trim(), "Chờ xử lý", StringComparison.OrdinalIgnoreCase);
            if (!dungNguoiBao || !dangChoXuLy)
            {
                MessageBox.Show("Bạn chỉ có thể hủy báo cáo do chính mình gửi khi Admin chưa tiếp nhận xử lý!");
                return;
            }

            if (MessageBox.Show($"Bạn muốn hủy báo cáo của thiết bị '{tenCSVCChon}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlDelete = @"
                                DELETE FROM BaoCaoHuHong
                                WHERE MaCSVC = @MaCSVC
                                  AND LOWER(LTRIM(RTRIM(NguoiBaoCao))) = LOWER(@NguoiBao)
                                  AND TrangThaiXuLy = N'Chờ xử lý';";

                            int deleted;
                            using (var cmd = new SqlCommand(sqlDelete, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                                cmd.Parameters.AddWithValue("@NguoiBao", tenDangNhap);
                                deleted = cmd.ExecuteNonQuery();
                            }

                            if (deleted == 0)
                            {
                                tran.Rollback();
                                MessageBox.Show("Báo cáo này đã được Admin tiếp nhận xử lý nên không thể hủy!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                TaiLaiToanBo();
                                return;
                            }

                            string sqlRestore = @"
                                IF NOT EXISTS (
                                    SELECT 1 FROM BaoCaoHuHong
                                    WHERE MaCSVC = @MaCSVC
                                      AND TrangThaiXuLy IN (N'Chờ xử lý', N'Cần sửa chữa', N'Đang sửa chữa')
                                )
                                    UPDATE CoSoVatChat SET TinhTrang = N'Đang sử dụng' WHERE Ma = @MaCSVC;";

                            using (var cmd = new SqlCommand(sqlRestore, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Đã hủy báo cáo thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiLaiToanBo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 6. Chức năng của Admin & Sự kiện chung

        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            if (!LaAdmin) return;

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

            string trangThaiPhieu = (trangThaiMoi == "Đang sử dụng" || trangThaiMoi == "Thanh lý")
                ? "Đã xử lý"
                : trangThaiMoi == "Hỏng"
                    ? "Chờ xử lý"
                    : trangThaiMoi;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlUpdateCSVC = @"
                                UPDATE CoSoVatChat 
                                SET TinhTrang = @TrangThaiMoi,
                                    GhiChu = CASE WHEN @GhiChu = N'' THEN GhiChu ELSE @GhiChu END
                                WHERE Ma = @MaCSVC;";

                            using (var cmd = new SqlCommand(sqlUpdateCSVC, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@TrangThaiMoi", trangThaiMoi);
                                cmd.Parameters.AddWithValue("@GhiChu", ghiChuAdmin);
                                cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                                cmd.ExecuteNonQuery();
                            }

                            string sqlUpdatePhieu = @"
                                UPDATE BaoCaoHuHong
                                SET TrangThaiXuLy = @TrangThaiPhieu,
                                    GhiChuAdmin = CASE WHEN @GhiChu = N'' THEN GhiChuAdmin ELSE @GhiChu END,
                                    NgayCapNhat = GETDATE()
                                WHERE MaCSVC = @MaCSVC
                                  AND TrangThaiXuLy IN (N'Chờ xử lý', N'Cần sửa chữa', N'Đang sửa chữa');";

                            using (var cmd = new SqlCommand(sqlUpdatePhieu, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@TrangThaiPhieu", trangThaiPhieu);
                                cmd.Parameters.AddWithValue("@GhiChu", ghiChuAdmin);
                                cmd.Parameters.AddWithValue("@MaCSVC", maCSVCChon);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show($"Đã cập nhật trạng thái sang '{trangThaiMoi}'!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật trạng thái: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) TaiLaiToanBo();
        }

        private void btnTaiLai_Click(object sender, EventArgs e) => TaiLaiToanBo();

        private void btnDong_Click(object sender, EventArgs e) => this.Close();

        private void dgvTrangThai_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        #endregion
    }
}