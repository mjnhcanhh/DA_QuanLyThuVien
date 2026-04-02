using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_NhaXuatBan : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false; // true = thêm, false = sửa

        public Frm_NhaXuatBan()
        {
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ NHÀ XUẤT BẢN TỰ ĐỘNG ============
        private string GetNextMaNXB()
        {
            string nextMaNXB = "NXB01";
            string sql = "SELECT MAX(MANXB) FROM NHAXUATBAN";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaNXB = result.ToString().Trim();
                        // Đảm bảo mã có prefix "NXB" và đủ dài để phân tích
                        if (maxMaNXB.StartsWith("NXB", StringComparison.OrdinalIgnoreCase) && maxMaNXB.Length > 3)
                        {
                            string numberPart = maxMaNXB.Substring(3);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaNXB = "NXB" + number.ToString("D2");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã Nhà Xuất Bản tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaNXB;
        }
        // =========================================================

        // ====== LOAD FORM ======
        private void Frm_NhaXuatBan_Load(object sender, EventArgs e)
        {
            // Thiết lập màu sắc và font chữ
            this.BackColor = Color.GhostWhite;
            dgvNhaXuatBan.BackgroundColor = Color.White;
            dgvNhaXuatBan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvNhaXuatBan.DefaultCellStyle.SelectionForeColor = Color.White;

            LoadNhaXuatBan();
            SetControls(false);

            // Cập nhật font cho controls
            dgvNhaXuatBan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvNhaXuatBan.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        }

        // ====== BẬT/TẮT Ô NHẬP ======
        private void SetControls(bool editing)
        {
            // Mã NXB luôn bị TẮT nhập thủ công
            txtMaNXB.Enabled = false; // <<< ĐÃ SỬA: Luôn tắt nhập thủ công

            txtTenNXB.Enabled = editing;
            txtDiaChi.Enabled = editing;
            txtDienThoai.Enabled = editing;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing && dgvNhaXuatBan.Rows.Count > 0;
            btnXoa.Enabled = !editing && dgvNhaXuatBan.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        private void ClearInputs()
        {
            txtMaNXB.Clear();
            txtTenNXB.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
        }

        // ====== LOAD NXB TỪ DB (sp_NhaXuatBan_SelectAll) ======
        private void LoadNhaXuatBan()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_NhaXuatBan_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvNhaXuatBan.DataSource = dt;
                    lblTongSo.Text = "Tổng số Nhà Xuất Bản: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách Nhà Xuất Bản: " + ex.Message, "Lỗi");
            }

            FormatGrid();
        }

        private void FormatGrid()
        {
            if (dgvNhaXuatBan.Columns.Count == 0) return;

            dgvNhaXuatBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (dgvNhaXuatBan.Columns.Contains("MANXB"))
            {
                dgvNhaXuatBan.Columns["MANXB"].HeaderText = "Mã NXB";
                dgvNhaXuatBan.Columns["MANXB"].Width = 100;
            }
            if (dgvNhaXuatBan.Columns.Contains("TENNXB"))
            {
                dgvNhaXuatBan.Columns["TENNXB"].HeaderText = "Tên NXB";
                dgvNhaXuatBan.Columns["TENNXB"].Width = 250;
            }
            if (dgvNhaXuatBan.Columns.Contains("SDT"))
            {
                dgvNhaXuatBan.Columns["SDT"].HeaderText = "Điện Thoại";
                dgvNhaXuatBan.Columns["SDT"].Width = 120;
            }
            if (dgvNhaXuatBan.Columns.Contains("DIACHI"))
            {
                dgvNhaXuatBan.Columns["DIACHI"].HeaderText = "Địa Chỉ";
                dgvNhaXuatBan.Columns["DIACHI"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            dgvNhaXuatBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaXuatBan.ReadOnly = true;
        }

        // ====== NÚT THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControls(true);

            // Tự động tạo mã Nhà Xuất Bản
            string nextMaNXB = GetNextMaNXB();
            if (string.IsNullOrEmpty(nextMaNXB))
            {
                SetControls(false); // Hủy thao tác nếu không lấy được mã
                _isAdding = false;
                return;
            }
            txtMaNXB.Text = nextMaNXB; // <<< ĐÃ SỬA: Gán mã tự động

            txtTenNXB.Focus(); // <<< ĐÃ SỬA: Chuyển focus sang Tên NXB
        }

        // ====== NÚT SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNXB.Text))
            {
                MessageBox.Show("Vui lòng chọn Nhà Xuất Bản cần sửa!", "Thông báo");
                return;
            }

            _isAdding = false;
            SetControls(true);
            // txtMaNXB.Enabled = false; // Dòng này không cần thiết vì đã xử lý trong SetControls
            txtTenNXB.Focus();
        }

        // ====== NÚT LƯU (THÊM / SỬA) - DÙNG SP ======
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNXB.Text) ||
                string.IsNullOrWhiteSpace(txtTenNXB.Text))
            {
                MessageBox.Show("Mã và Tên Nhà Xuất Bản không được để trống!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = _isAdding ? "sp_NhaXuatBan_Insert" : "sp_NhaXuatBan_Update";

                    // === SỬ DỤNG ADD() RÕ RÀNG VỚI KIỂU DỮ LIỆU CHÍNH XÁC ===
                    cmd.Parameters.Add("@MaNXB", SqlDbType.Char, 5).Value = txtMaNXB.Text.Trim();
                    cmd.Parameters.Add("@TenNXB", SqlDbType.NVarChar, 100).Value = txtTenNXB.Text.Trim();

                    // Địa chỉ và Điện thoại có thể null/empty
                    object dcValue = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? (object)DBNull.Value : txtDiaChi.Text.Trim();
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 255).Value = dcValue;

                    object dtValue = string.IsNullOrWhiteSpace(txtDienThoai.Text) ? (object)DBNull.Value : txtDienThoai.Text.Trim();
                    cmd.Parameters.Add("@DienThoai", SqlDbType.VarChar, 15).Value = dtValue;
                    // =========================================================

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                LoadNhaXuatBan();
                _isAdding = false;
                SetControls(false);
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi lưu Nhà Xuất Bản: ";
                if (sqlex.Number == 2627 || sqlex.Number == 2601) // Lỗi PK/Unique
                {
                    if (_isAdding && sqlex.Message.Contains("PRIMARY KEY"))
                    {
                        errorMessage += "Mã Nhà Xuất Bản (MANXB) đã tồn tại. Vui lòng thử lại để lấy mã mới.";
                    }
                    else
                    {
                        errorMessage += "Tên Nhà Xuất Bản có thể đã bị trùng lặp.";
                    }
                }
                else if (sqlex.Number == 515) // Lỗi NULL không hợp lệ
                {
                    errorMessage += "Vui lòng nhập đầy đủ các trường bắt buộc (Mã NXB, Tên NXB).";
                }
                else if (sqlex.Number == 8152) // Lỗi Truncation
                {
                    errorMessage += "Dữ liệu quá dài so với quy định. Vui lòng kiểm tra lại độ dài Mã NXB (5 ký tự), Tên NXB (100 ký tự), Địa chỉ (255 ký tự) và Điện thoại (15 ký tự).";
                }
                else // Lỗi SQL khác
                {
                    errorMessage += sqlex.Message;
                }

                MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.MaVuaChon = txtMaNXB.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public string MaVuaChon { get; set; }

        // ====== NÚT XÓA - DÙNG SP: sp_NhaXuatBan_Delete ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNXB.Text))
            {
                MessageBox.Show("Vui lòng chọn Nhà Xuất Bản cần xóa!", "Thông báo");
                return;
            }

            string maNXB = txtMaNXB.Text.Trim();

            if (MessageBox.Show($"Bạn có chắc muốn xóa Nhà Xuất Bản {maNXB}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_NhaXuatBan_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MaNXB", SqlDbType.Char, 5).Value = maNXB;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa Nhà Xuất Bản thành công!", "Thông báo");
                LoadNhaXuatBan();
                ClearInputs();
            }
            // BẮT LỖI SQL ĐỂ XỬ LÝ LỖI KHÓA NGOẠI
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi xóa Nhà Xuất Bản: ";
                if (sqlex.Number == 547) // Lỗi Foreign Key Constraint (Khóa Ngoại)
                {
                    errorMessage += "Không thể xóa NXB này vì đang có sách (SACH) tham chiếu đến nó. Vui lòng xóa/cập nhật các sách liên quan trước.";
                }
                else
                {
                    errorMessage += sqlex.Message;
                }
                MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== NÚT HỦY ======
        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            SetControls(false);
            LoadNhaXuatBan(); // Tải lại dữ liệu gốc
        }

        // ====== NÚT THOÁT ======
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ====== CLICK LÊN LƯỚI NXB ======
        private void dgvNhaXuatBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhaXuatBan.CurrentRow == null)
                return;

            DataGridViewRow row = dgvNhaXuatBan.CurrentRow;

            txtMaNXB.Text = row.Cells["MANXB"].Value?.ToString();
            txtTenNXB.Text = row.Cells["TENNXB"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DIACHI"].Value?.ToString();
            txtDienThoai.Text = row.Cells["SDT"].Value?.ToString();

            _isAdding = false;
            SetControls(false);
        }
    }
}