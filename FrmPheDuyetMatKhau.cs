using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    public partial class FrmPheDuyetMatKhau : Form
    {
        #region 1. Khai báo biến & Khởi tạo

        private int maYeuCauChon = 0;
        private string maTaiKhoanChon = "";
        private string trangThaiChon = "";

        // Màu hiển thị trạng thái trên bảng
        private readonly Color mauChoDuyet = Color.FromArgb(254, 249, 195);
        private readonly Color mauDaDuyet = Color.Honeydew;
        private readonly Color mauTuChoi = Color.MistyRose;

        public FrmPheDuyetMatKhau()
        {
            InitializeComponent();
            LoadDanhSachYeuCau();
        }

        private bool DangChonYeuCauChoDuyet => maYeuCauChon > 0 && trangThaiChon == "Chờ duyệt";

        #endregion

        #region 2. Chế độ nhúng vào FrmAdmin

        public void CheDoNhung(Action khiQuayLai)
        {
            // 1. Ẩn sidebar trái của form con
            pnlSidebar.Visible = false;

            // 2. Đưa 3 nút thao tác xuống dưới cùng panelDetail
            var flpActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 46,
                Padding = new Padding(0, 6, 0, 0)
            };

            flpActions.Controls.Add(btnTaiLai);
            flpActions.Controls.Add(btnTuChoi);
            flpActions.Controls.Add(btnDuyet);

            foreach (Button btn in new[] { btnDuyet, btnTuChoi, btnTaiLai })
            {
                btn.Size = new Size(165, 36);
                btn.Padding = new Padding(8, 0, 0, 0);
                btn.Margin = new Padding(10, 0, 0, 0);
            }

            panelDetail.Height = 235;
            panelDetail.Controls.Add(flpActions);

            // 3. Tạo nút "Quay lại CSVC" ở góc phải tiêu đề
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

        #region 3. Tải danh sách & Chọn dòng

        private void LoadDanhSachYeuCau()
        {
            string sql = @"
                SELECT MaYeuCau, MaTaiKhoan, TenDangNhap, Gmail, NgayYeuCau, TrangThai
                FROM YeuCauQuenMatKhau
                ORDER BY CASE WHEN TrangThai = N'Chờ duyệt' THEN 0 ELSE 1 END, NgayYeuCau DESC";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var da = new SqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        dgvYeuCau.AutoGenerateColumns = false;
                        dgvYeuCau.DataSource = dt;
                    }
                }

                dgvYeuCau.Columns["colNgayYC"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                int soChoDuyet = ToMauDanhSach();

                lblBanner.Text = soChoDuyet > 0
                    ? $"QUẢN LÝ PHÊ DUYỆT QUÊN MẬT KHẨU ({soChoDuyet} yêu cầu chờ duyệt)"
                    : "QUẢN LÝ PHÊ DUYỆT QUÊN MẬT KHẨU";

                DatLaiForm();

                // Tự động chọn yêu cầu 'Chờ duyệt' đầu tiên nếu có
                if (dgvYeuCau.Rows.Count > 0 &&
                    (dgvYeuCau.Rows[0].Cells["colTrangThai"].Value?.ToString() ?? "") == "Chờ duyệt")
                {
                    ChonDong(0);
                }
                else
                {
                    CapNhatTrangThaiGiaoDien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách yêu cầu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ToMauDanhSach()
        {
            int soChoDuyet = 0;
            foreach (DataGridViewRow row in dgvYeuCau.Rows)
            {
                string trangThai = row.Cells["colTrangThai"].Value?.ToString() ?? "";
                if (trangThai == "Chờ duyệt")
                {
                    row.DefaultCellStyle.BackColor = mauChoDuyet;
                    soChoDuyet++;
                }
                else if (trangThai == "Đã duyệt")
                {
                    row.DefaultCellStyle.BackColor = mauDaDuyet;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = mauTuChoi;
                }
            }
            return soChoDuyet;
        }

        private void ChonDong(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvYeuCau.Rows.Count) return;

            DataGridViewRow row = dgvYeuCau.Rows[rowIndex];
            row.Selected = true;

            maYeuCauChon = Convert.ToInt32(row.Cells["colMaYC"].Value);
            maTaiKhoanChon = row.Cells["colMaTK"].Value?.ToString() ?? "";
            trangThaiChon = row.Cells["colTrangThai"].Value?.ToString() ?? "";

            txtTenDN.Text = row.Cells["colTenDN"].Value?.ToString() ?? "";
            txtGmail.Text = row.Cells["colGmail"].Value?.ToString() ?? "";
            txtMatKhauMoi.Clear();

            CapNhatTrangThaiGiaoDien();
        }

        private void DatLaiForm()
        {
            maYeuCauChon = 0;
            maTaiKhoanChon = "";
            trangThaiChon = "";
            txtTenDN.Clear();
            txtGmail.Clear();
            txtMatKhauMoi.Clear();
            dgvYeuCau.ClearSelection();
        }

        private void CapNhatTrangThaiGiaoDien()
        {
            bool choPhepXuLy = DangChonYeuCauChoDuyet;

            btnDuyet.Enabled = choPhepXuLy;
            btnTuChoi.Enabled = choPhepXuLy;
            btnTaoMK.Enabled = choPhepXuLy;
            txtMatKhauMoi.ReadOnly = !choPhepXuLy;

            if (maYeuCauChon == 0)
            {
                lblDetail.Text = "Thông tin yêu cầu";
                lblGhiChuMK.Text = "• Chọn một yêu cầu có trạng thái 'Chờ duyệt' ở bảng trên để cấp lại mật khẩu.";
            }
            else if (choPhepXuLy)
            {
                lblDetail.Text = $"Cấp lại mật khẩu cho tài khoản: {txtTenDN.Text} (Đang chờ duyệt)";
                lblGhiChuMK.Text = "• Nhập mật khẩu mới (≥ 8 ký tự, chữ hoa, số, ký tự đặc biệt) hoặc bấm 'Tạo MK ngẫu nhiên', rồi bấm 'Duyệt & Cấp MK'.";
            }
            else
            {
                lblDetail.Text = $"Chi tiết yêu cầu của '{txtTenDN.Text}' — Trạng thái: {trangThaiChon.ToUpper()}";
                lblGhiChuMK.Text = $"• Yêu cầu này đã được xử lý ({trangThaiChon}). Bạn chỉ có thể thao tác trên các yêu cầu 'Chờ duyệt'.";
            }
        }

        private void dgvYeuCau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ChonDong(e.RowIndex);
        }

        #endregion

        #region 4. Xử lý Duyệt, Từ chối & Tạo mật khẩu

        private bool KiemTraMatKhauHopLe(string matKhau)
        {
            return matKhau.Length >= 8
                && Regex.IsMatch(matKhau, "[A-Z]")
                && Regex.IsMatch(matKhau, "[0-9]")
                && Regex.IsMatch(matKhau, @"[^a-zA-Z0-9\s]");
        }

        private void btnTaoMK_Click(object sender, EventArgs e)
        {
            if (!DangChonYeuCauChoDuyet) return;

            var rnd = new Random();
            txtMatKhauMoi.Text = "User@" + rnd.Next(1000, 9999) + (char)rnd.Next('A', 'Z' + 1);
            txtMatKhauMoi.Focus();
            txtMatKhauMoi.SelectAll();
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            if (!DangChonYeuCauChoDuyet)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu đang 'Chờ duyệt'!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string mkMoi = txtMatKhauMoi.Text.Trim();
            if (!KiemTraMatKhauHopLe(mkMoi))
            {
                MessageBox.Show(
                    "Mật khẩu mới chưa đúng định dạng!\n\n" +
                    "• Tối thiểu 8 ký tự\n" +
                    "• Có ít nhất 1 chữ in hoa (A-Z)\n" +
                    "• Có ít nhất 1 chữ số (0-9)\n" +
                    "• Có ít nhất 1 ký tự đặc biệt (@, #, $, !...)",
                    "Mật khẩu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                $"Xác nhận cấp lại mật khẩu cho tài khoản sau?\n\n" +
                $"• Tên đăng nhập: {txtTenDN.Text}\n" +
                $"• Gmail nhận thông báo: {txtGmail.Text}\n" +
                $"• Mật khẩu mới: {mkMoi}\n\n" +
                $"Mật khẩu mới sẽ được tự động sao chép (Copy) để bạn gửi cho người dùng.",
                "Xác nhận phê duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd1 = new SqlCommand("UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE MaTaiKhoan = @MaTK", conn, tran))
                            {
                                cmd1.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 255).Value = mkMoi;
                                cmd1.Parameters.Add("@MaTK", SqlDbType.VarChar, 10).Value = maTaiKhoanChon;
                                cmd1.ExecuteNonQuery();
                            }

                            using (var cmd2 = new SqlCommand("UPDATE YeuCauQuenMatKhau SET TrangThai = N'Đã duyệt' WHERE MaYeuCau = @MaYC", conn, tran))
                            {
                                cmd2.Parameters.Add("@MaYC", SqlDbType.Int).Value = maYeuCauChon;
                                cmd2.ExecuteNonQuery();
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

                Clipboard.SetText(mkMoi);

                MessageBox.Show(
                    $"Đã phê duyệt và cập nhật mật khẩu thành công!\n\n" +
                    $"• Tài khoản: {txtTenDN.Text}\n" +
                    $"• Mật khẩu mới: {mkMoi} (Đã tự động Copy)\n\n" +
                    $"Hãy gửi mật khẩu mới này cho người dùng qua Gmail: {txtGmail.Text}",
                    "Cấp lại mật khẩu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachYeuCau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phê duyệt: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            if (!DangChonYeuCauChoDuyet)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu đang 'Chờ duyệt' để từ chối!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                $"Bạn có chắc muốn từ chối yêu cầu cấp lại mật khẩu của '{txtTenDN.Text}'?",
                "Xác nhận từ chối", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (var cmd = new SqlCommand("UPDATE YeuCauQuenMatKhau SET TrangThai = N'Từ chối' WHERE MaYeuCau = @MaYC", conn))
                    {
                        cmd.Parameters.Add("@MaYC", SqlDbType.Int).Value = maYeuCauChon;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã từ chối yêu cầu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachYeuCau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi từ chối yêu cầu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 5. Sự kiện nút phụ

        private void btnTaiLai_Click(object sender, EventArgs e) => LoadDanhSachYeuCau();

        private void btnDong_Click(object sender, EventArgs e) => this.Close();

        #endregion
    }
}