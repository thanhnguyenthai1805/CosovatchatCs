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
        private int maYeuCauChon = 0;
        private string maTaiKhoanChon = "";
        private string trangThaiChon = "";

        public FrmPheDuyetMatKhau()
        {
            InitializeComponent();
            LoadDanhSachYeuCau();
        }

        private bool KiemTraMatKhau(string matKhau)
        {
            return matKhau.Length >= 8
                && Regex.IsMatch(matKhau, "[A-Z]")
                && Regex.IsMatch(matKhau, "[0-9]")
                && Regex.IsMatch(matKhau, @"[^a-zA-Z0-9\s]");
        }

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
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvYeuCau.AutoGenerateColumns = false;
                        dgvYeuCau.DataSource = dt;
                    }
                }

                dgvYeuCau.Columns["colNgayYC"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                foreach (DataGridViewRow row in dgvYeuCau.Rows)
                {
                    string tt = row.Cells["colTrangThai"].Value?.ToString() ?? "";
                    if (tt == "Chờ duyệt")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                    else if (tt == "Đã duyệt")
                        row.DefaultCellStyle.BackColor = Color.Honeydew;
                    else
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                }

                maYeuCauChon = 0;
                maTaiKhoanChon = "";
                trangThaiChon = "";
                txtTenDN.Clear();
                txtGmail.Clear();
                txtMatKhauMoi.Clear();
                dgvYeuCau.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách yêu cầu: " + ex.Message);
            }
        }

        private void dgvYeuCau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvYeuCau.Rows[e.RowIndex];
            maYeuCauChon = Convert.ToInt32(row.Cells["colMaYC"].Value);
            maTaiKhoanChon = row.Cells["colMaTK"].Value?.ToString() ?? "";
            trangThaiChon = row.Cells["colTrangThai"].Value?.ToString() ?? "";

            txtTenDN.Text = row.Cells["colTenDN"].Value?.ToString() ?? "";
            txtGmail.Text = row.Cells["colGmail"].Value?.ToString() ?? "";
            txtMatKhauMoi.Clear();
        }

        private void btnTaoMK_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            txtMatKhauMoi.Text = "User@" + rnd.Next(1000, 9999) + (char)rnd.Next('A', 'Z' + 1);
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            if (maYeuCauChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu trong bảng!");
                return;
            }

            if (trangThaiChon != "Chờ duyệt")
            {
                MessageBox.Show("Yêu cầu này đã được xử lý trước đó!");
                return;
            }

            string mkMoi = txtMatKhauMoi.Text.Trim();
            if (!KiemTraMatKhau(mkMoi))
            {
                MessageBox.Show(
                    "Mật khẩu mới không hợp lệ!\nCần tối thiểu 8 ký tự, gồm chữ hoa, chữ số và ký tự đặc biệt.",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlTK = "UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE MaTaiKhoan = @MaTK";
                            using (SqlCommand cmd1 = new SqlCommand(sqlTK, conn, tran))
                            {
                                cmd1.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 255).Value = mkMoi;
                                cmd1.Parameters.Add("@MaTK", SqlDbType.VarChar, 10).Value = maTaiKhoanChon;
                                cmd1.ExecuteNonQuery();
                            }

                            string sqlYC = "UPDATE YeuCauQuenMatKhau SET TrangThai = N'Đã duyệt' WHERE MaYeuCau = @MaYC";
                            using (SqlCommand cmd2 = new SqlCommand(sqlYC, conn, tran))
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

                MessageBox.Show($"Đã phê duyệt và đặt mật khẩu mới cho tài khoản '{txtTenDN.Text}' thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachYeuCau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phê duyệt: " + ex.Message);
            }
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            if (maYeuCauChon == 0 || trangThaiChon != "Chờ duyệt")
            {
                MessageBox.Show("Vui lòng chọn yêu cầu đang 'Chờ duyệt' để từ chối!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn từ chối yêu cầu này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string sql = "UPDATE YeuCauQuenMatKhau SET TrangThai = N'Từ chối' WHERE MaYeuCau = @MaYC";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaYC", SqlDbType.Int).Value = maYeuCauChon;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã từ chối yêu cầu!");
                LoadDanhSachYeuCau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi từ chối yêu cầu: " + ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadDanhSachYeuCau();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}