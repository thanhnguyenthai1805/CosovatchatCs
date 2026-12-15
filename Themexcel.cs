using ExcelDataReader;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLyCoSoVatChat
{
    public partial class Themexcel : Form
    {
        #region 1. Khai báo biến & Khởi tạo

        private DataTable dtExcel;
        private static DateTime thoiGianCuoi = DateTime.MinValue;

        public Themexcel()
        {
            InitializeComponent();

            CheDoXem();
            txtDuongdan.ReadOnly = true;
            txtThongbao.ReadOnly = true;
            txtTongsodong.ReadOnly = true;
            txtHople.ReadOnly = true;
            txtKhonghople.ReadOnly = true;
            btnLuuExcel.Enabled = false;

            dgvExcel.AutoGenerateColumns = false;
            dgvExcel.AllowUserToAddRows = false;
            dgvExcel.CellClick += dgvExcel_CellClick;
        }

        private string TaoMaTuDong()
        {
            DateTime hienTai = DateTime.Now;
            if (hienTai <= thoiGianCuoi)
                hienTai = thoiGianCuoi.AddMilliseconds(1);

            thoiGianCuoi = hienTai;
            return hienTai.ToString("yyyyMMddHHmmssfff");
        }

        #endregion

        #region 2. Chế độ Xem / Sửa & Đặt lại giao diện

        private void CheDoXem()
        {
            btnSuaexcel.Visible = true;
            btnLuusua.Visible = false;
            dgvExcel.ReadOnly = true;
        }

        private void CheDoSua()
        {
            btnSuaexcel.Visible = false;
            btnLuusua.Visible = true;
            dgvExcel.ReadOnly = false;

            if (dgvExcel.Columns.Contains("colloiexcel"))
                dgvExcel.Columns["colloiexcel"].ReadOnly = true;
        }

        private void XoaTrangDuLieu()
        {
            dtExcel = null;
            dgvExcel.DataSource = null;
            btnLuuExcel.Enabled = false;

            txtDuongdan.Clear();
            txtThongbao.Clear();
            txtTongsodong.Clear();
            txtHople.Clear();
            txtKhonghople.Clear();
        }

        #endregion

        #region 3. Kiểm tra dữ liệu & Lấy danh mục từ SQL

        private Dictionary<string, string> LayDanhSachLoai()
        {
            var danhSach = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                using (var cmd = new SqlCommand("SELECT MaLoai, TenLoai FROM LoaiCoSoVatChat", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ma = reader["MaLoai"].ToString();
                        string ten = reader["TenLoai"].ToString().Trim();
                        danhSach[ten] = ma;
                    }
                }
            }

            return danhSach;
        }

        private HashSet<string> LayDanhSachTinhTrang()
        {
            var danhSach = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                using (var cmd = new SqlCommand("SELECT TenTinhTrang FROM TinhTrangCoSoVatChat", conn))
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

        private string KiemTraMotDong(DataRow row, Dictionary<string, string> danhSachLoai, HashSet<string> danhSachTinhTrang)
        {
            var loi = new List<string>();

            string ten = Convert.ToString(row["Ten"])?.Trim() ?? "";
            string loai = Convert.ToString(row["Loai"])?.Trim() ?? "";
            string phong = Convert.ToString(row["PhongKhuVuc"])?.Trim() ?? "";
            string soLuongText = Convert.ToString(row["SoLuong"])?.Trim() ?? "";
            string tinhTrang = Convert.ToString(row["TinhTrang"])?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(ten))
                loi.Add("Tên không được để trống");

            if (string.IsNullOrWhiteSpace(loai) || !danhSachLoai.ContainsKey(loai))
                loi.Add("Loại không tồn tại trong SQL");

            if (string.IsNullOrWhiteSpace(phong))
                loi.Add("Phòng/Khu vực không được để trống");

            if (!int.TryParse(soLuongText, out int soLuong) || soLuong < 0)
                loi.Add("Số lượng phải là số nguyên không âm");

            if (string.IsNullOrWhiteSpace(tinhTrang) || !danhSachTinhTrang.Contains(tinhTrang))
                loi.Add("Tình trạng không tồn tại trong SQL");

            return loi.Count == 0 ? "Hợp lệ" : string.Join("; ", loi);
        }

        private void KiemTraVaCapNhatBang()
        {
            if (dtExcel == null) return;

            var danhSachLoai = LayDanhSachLoai();
            var danhSachTinhTrang = LayDanhSachTinhTrang();

            if (!dtExcel.Columns.Contains("Loi"))
                dtExcel.Columns.Add("Loi", typeof(string));

            int hopLe = 0;
            int khongHopLe = 0;

            foreach (DataRow row in dtExcel.Rows)
            {
                string ketQua = KiemTraMotDong(row, danhSachLoai, danhSachTinhTrang);
                row["Loi"] = ketQua;

                if (ketQua == "Hợp lệ")
                    hopLe++;
                else
                    khongHopLe++;
            }

            dgvExcel.DataSource = dtExcel;
            dgvExcel.Refresh();

            foreach (DataGridViewRow row in dgvExcel.Rows)
            {
                string loi = row.Cells["colloiexcel"].Value?.ToString();
                row.DefaultCellStyle.BackColor = (loi == "Hợp lệ") ? Color.Honeydew : Color.MistyRose;
            }

            int tong = dtExcel.Rows.Count;
            txtTongsodong.Text = tong.ToString();
            txtHople.Text = hopLe.ToString();
            txtKhonghople.Text = khongHopLe.ToString();

            btnLuuExcel.Enabled = tong > 0 && khongHopLe == 0;

            if (khongHopLe == 0 && tong > 0)
            {
                txtThongbao.ForeColor = Color.Green;
                txtThongbao.Text = "Tất cả dữ liệu đều hợp lệ! Có thể lưu vào hệ thống.";
            }
            else
            {
                txtThongbao.ForeColor = Color.Red;
                txtThongbao.Text = $"Có {khongHopLe} dòng không hợp lệ. Vui lòng kiểm tra cột Kết quả kiểm tra!";
            }
        }

        #endregion

        #region 4. Đọc file Excel, Sửa trên lưới & Lưu vào SQL

        private void btnchonFile_Click(object sender, EventArgs e)
        {
            using (var openFile = new OpenFileDialog())
            {
                openFile.Title = "Chọn file Excel";
                openFile.Filter = "Excel Files|*.xlsx;*.xls";

                if (openFile.ShowDialog() != DialogResult.OK) return;

                try
                {
                    XoaTrangDuLieu();
                    txtDuongdan.Text = openFile.FileName;

                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                    using (var stream = File.Open(openFile.FileName, FileMode.Open, FileAccess.Read))
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = reader.AsDataSet(new ExcelDataSetConfiguration
                        {
                            ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                        });

                        if (result.Tables.Count == 0)
                            throw new Exception("File Excel không có dữ liệu.");

                        dtExcel = result.Tables[0];
                    }

                    string[] cotBatBuoc = { "Ten", "Loai", "PhongKhuVuc", "SoLuong", "TinhTrang", "GhiChu" };
                    foreach (string cot in cotBatBuoc)
                    {
                        if (!dtExcel.Columns.Contains(cot))
                            throw new Exception("File Excel thiếu cột: " + cot);
                    }

                    if (dtExcel.Rows.Count == 0)
                        throw new Exception("File Excel không có dòng dữ liệu.");

                    CheDoXem();
                    KiemTraVaCapNhatBang();
                }
                catch (Exception ex)
                {
                    XoaTrangDuLieu();
                    txtThongbao.ForeColor = Color.Red;
                    txtThongbao.Text = "Đọc file thất bại.";

                    MessageBox.Show(ex.Message, "Lỗi đọc Excel",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnSuaexcel_Click(object sender, EventArgs e)
        {
            if (dgvExcel.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để sửa!");
                return;
            }
            CheDoSua();
        }

        private void btnLuusua_Click(object sender, EventArgs e)
        {
            dgvExcel.EndEdit();
            if (dgvExcel.DataSource != null)
                this.BindingContext[dgvExcel.DataSource].EndCurrentEdit();

            KiemTraVaCapNhatBang();
            CheDoXem();

            MessageBox.Show("Đã lưu chỉnh sửa và cập nhật kết quả kiểm tra!");
        }

        private void btnLuuExcel_Click(object sender, EventArgs e)
        {
            if (dtExcel == null || dtExcel.Rows.Count == 0)
            {
                MessageBox.Show("Bạn chưa chọn file Excel!");
                return;
            }

            foreach (DataRow row in dtExcel.Rows)
            {
                if (row["Loi"]?.ToString() != "Hợp lệ")
                {
                    MessageBox.Show("Vui lòng sửa tất cả lỗi trước khi lưu!");
                    return;
                }
            }

            if (MessageBox.Show("Bạn có chắc muốn lưu dữ liệu vào hệ thống?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var danhSachLoai = LayDanhSachLoai();

                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string sql = @"
                                INSERT INTO CoSoVatChat (Ma, Ten, MaLoai, PhongKhuVuc, SoLuong, TinhTrang, NgayNhap, GhiChu)
                                VALUES (@Ma, @Ten, @MaLoai, @PhongKhuVuc, @SoLuong, @TinhTrang, @NgayNhap, @GhiChu)";

                            foreach (DataRow row in dtExcel.Rows)
                            {
                                string loai = row["Loai"].ToString().Trim();
                                string ghiChu = row["GhiChu"].ToString().Trim();

                                using (var cmd = new SqlCommand(sql, conn, transaction))
                                {
                                    cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 30).Value = TaoMaTuDong();
                                    cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 200).Value = row["Ten"].ToString().Trim();
                                    cmd.Parameters.Add("@MaLoai", SqlDbType.VarChar, 30).Value = danhSachLoai[loai];
                                    cmd.Parameters.Add("@PhongKhuVuc", SqlDbType.NVarChar, 200).Value = row["PhongKhuVuc"].ToString().Trim();
                                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = Convert.ToInt32(row["SoLuong"]);
                                    cmd.Parameters.Add("@TinhTrang", SqlDbType.NVarChar, 100).Value = row["TinhTrang"].ToString().Trim();
                                    cmd.Parameters.Add("@NgayNhap", SqlDbType.Date).Value = DateTime.Today;
                                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value =
                                        string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu;

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Nhập dữ liệu Excel thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (laCheDoNhung)
                {
                    XoaTrangDuLieu();
                }
                else
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvExcel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string loi = dgvExcel.Rows[e.RowIndex].Cells["colloiexcel"].Value?.ToString() ?? "";
            if (loi == "Hợp lệ")
            {
                txtThongbao.ForeColor = Color.Green;
                txtThongbao.Text = $"Dòng {e.RowIndex + 1} hợp lệ. Có thể lưu vào SQL.";
            }
            else
            {
                txtThongbao.ForeColor = Color.Red;
                txtThongbao.Text = $"Dòng {e.RowIndex + 1} không hợp lệ: {loi}";
            }
        }

        #endregion

        #region 5. Sự kiện đóng & Designer trống

        private void btnDong_Click(object sender, EventArgs e) => this.Close();
        private void btnDong_Click_1(object sender, EventArgs e) => this.Close();
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void dgvExcel_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        #endregion
    }
}