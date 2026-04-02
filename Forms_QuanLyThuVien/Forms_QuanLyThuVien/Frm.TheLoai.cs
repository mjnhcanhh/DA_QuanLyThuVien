using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TheLoai : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false; // true = thêm, false = sửa

        public Frm_TheLoai()
        {
            // Thiết lập font mặc định cho form
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ THỂ LOẠI TỰ ĐỘNG ============
        private string GetNextMaTL()
        {
            string nextMaTL = "TL001";
            string sql = "SELECT MAX(MATL) FROM THELOAI";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaTL = result.ToString().Trim();
                        // Đảm bảo mã có prefix "TL" và đủ dài để phân tích
                        if (maxMaTL.StartsWith("TL", StringComparison.OrdinalIgnoreCase) && maxMaTL.Length > 2)
                        {
                            string numberPart = maxMaTL.Substring(2);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaTL = "TL" + number.ToString("D3");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã thể loại tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaTL;
        }
        // ======================================================

        // ====== LOAD FORM ======
        private void Frm_TheLoai_Load(object sender, EventArgs e)
        {
            // Thiết lập màu sắc và font chữ
            this.BackColor = Color.GhostWhite;
            dgvTheLoai.BackgroundColor = Color.White;
            dgvTheLoai.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvTheLoai.DefaultCellStyle.SelectionForeColor = Color.White;

            LoadTheLoai();
            SetControls(false);

            // Tăng font cho label + button
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                    c.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                if (c is Button)
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }

            dgvTheLoai.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvTheLoai.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        }

        // ====== BẬT/TẮT Ô NHẬP ======
        private void SetControls(bool editing)
        {
            // Mã TL luôn bị TẮT nhập thủ công
            txtMaTL.Enabled = false; // <<< ĐÃ SỬA: Luôn tắt nhập thủ công

            txtTenTL.Enabled = editing;
            txtMoTa.Enabled = editing;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing && dgvTheLoai.Rows.Count > 0;
            btnXoa.Enabled = !editing && dgvTheLoai.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        private void ClearInputs()
        {
            txtMaTL.Clear();
            txtTenTL.Clear();
            txtMoTa.Clear();
        }

        // ====== LOAD THỂ LOẠI TỪ DB (sp_TheLoai_SelectAll) ======
        private void LoadTheLoai()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_TheLoai_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTheLoai.DataSource = dt;
                    lblTongSo.Text = "Tổng số thể loại: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách thể loại: " + ex.Message, "Lỗi");
            }

            FormatGrid();
        }

        public string MaVuaChon { get; set; }

        private void FormatGrid()
        {
            if (dgvTheLoai.Columns.Count == 0) return;

            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (dgvTheLoai.Columns.Contains("MATL"))
            {
                dgvTheLoai.Columns["MATL"].HeaderText = "Mã TL";
                dgvTheLoai.Columns["MATL"].Width = 100;
            }
            if (dgvTheLoai.Columns.Contains("TENTL"))
            {
                dgvTheLoai.Columns["TENTL"].HeaderText = "Tên Thể loại";
                dgvTheLoai.Columns["TENTL"].Width = 250;
            }
            if (dgvTheLoai.Columns.Contains("MOTA"))
            {
                dgvTheLoai.Columns["MOTA"].HeaderText = "Mô tả";
                dgvTheLoai.Columns["MOTA"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.ReadOnly = true;
        }

        // ====== NÚT THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControls(true);

            // Tự động tạo mã thể loại
            string nextMaTL = GetNextMaTL();
            if (string.IsNullOrEmpty(nextMaTL))
            {
                SetControls(false); // Hủy thao tác nếu không lấy được mã
                _isAdding = false;
                return;
            }
            txtMaTL.Text = nextMaTL; // <<< ĐÃ SỬA: Gán mã tự động

            txtTenTL.Focus(); // <<< ĐÃ SỬA: Chuyển focus sang Tên thể loại
        }

        // ====== NÚT SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTL.Text))
            {
                MessageBox.Show("Vui lòng chọn thể loại cần sửa!", "Thông báo");
                return;
            }

            _isAdding = false;
            SetControls(true);
            // txtMaTL.Enabled = false; // Đã xử lý trong SetControls (luôn tắt)
            txtTenTL.Focus();
        }

        // ====== NÚT LƯU (THÊM / SỬA) - DÙNG SP ======
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTL.Text) ||
                string.IsNullOrWhiteSpace(txtTenTL.Text))
            {
                MessageBox.Show("Mã và Tên thể loại không được để trống!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Chọn SP tương ứng
                    cmd.CommandText = _isAdding ? "sp_TheLoai_Insert" : "sp_TheLoai_Update";

                    // === SỬ DỤNG ADD() RÕ RÀNG VỚI KIỂU DỮ LIỆU CHÍNH XÁC ===
                    cmd.Parameters.Add("@MaTL", SqlDbType.Char, 5).Value = txtMaTL.Text.Trim();
                    cmd.Parameters.Add("@TenTL", SqlDbType.NVarChar, 100).Value = txtTenTL.Text.Trim();

                    // Xử lý Mô tả có thể null (MOTA cho phép NULL trong bảng)
                    object moTaValue = string.IsNullOrWhiteSpace(txtMoTa.Text) ? (object)DBNull.Value : txtMoTa.Text.Trim();
                    cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 255).Value = moTaValue;
                    // =========================================================

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                LoadTheLoai();
                _isAdding = false;
                SetControls(false);
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi lưu thể loại: ";
                if (sqlex.Number == 2627 || sqlex.Number == 2601) // Lỗi vi phạm khóa chính/khóa duy nhất (PK/Unique)
                {
                    if (_isAdding && sqlex.Message.Contains("PRIMARY KEY"))
                    {
                        errorMessage += "Mã thể loại (MATL) đã tồn tại. Vui lòng thử lại để lấy mã mới."; // Sửa thông báo cho phù hợp với auto-generate
                    }
                    else if (sqlex.Message.Contains("UQ_THELOAI_TENTL"))
                    {
                        errorMessage += "Tên thể loại này đã tồn tại. Vui lòng chọn tên khác.";
                    }
                    else
                    {
                        errorMessage += "Dữ liệu bạn nhập đã bị trùng lặp (PK/Unique Key).";
                    }
                }
                else if (sqlex.Number == 515) // Lỗi NULL không hợp lệ (ví dụ: TENTL là NOT NULL)
                {
                    errorMessage += "Vui lòng nhập đầy đủ các trường bắt buộc (Mã TL, Tên TL).";
                }
                else if (sqlex.Number == 8152) // String or binary data would be truncated
                {
                    errorMessage += "Dữ liệu quá dài so với quy định. Vui lòng kiểm tra lại độ dài các trường (Mã TL phải là 5 ký tự).";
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

            this.MaVuaChon = txtMaTL.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ====== NÚT XÓA - DÙNG SP: sp_TheLoai_Delete ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTL.Text))
            {
                MessageBox.Show("Vui lòng chọn thể loại cần xóa!", "Thông báo");
                return;
            }

            string maTL = txtMaTL.Text.Trim();

            if (MessageBox.Show($"Bạn có chắc muốn xóa thể loại {maTL}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_TheLoai_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MaTL", SqlDbType.Char, 5).Value = maTL;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa thể loại thành công!", "Thông báo");
                LoadTheLoai();
                ClearInputs();
            }
            // BẮT LỖI SQL ĐỂ XỬ LÝ LỖI KHÓA NGOẠI
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi xóa thể loại: ";
                if (sqlex.Number == 547) // Lỗi Foreign Key Constraint (Khóa Ngoại)
                {
                    errorMessage += "Không thể xóa thể loại này vì đang có sách (SACH) tham chiếu đến nó. Vui lòng xóa/cập nhật các sách liên quan trước.";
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
            LoadTheLoai(); // Tải lại dữ liệu gốc
        }

        // ====== NÚT THOÁT ======
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ====== CLICK LÊN LƯỚI THỂ LOẠI ======
        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTheLoai.CurrentRow == null)
                return;

            DataGridViewRow row = dgvTheLoai.CurrentRow;

            txtMaTL.Text = row.Cells["MATL"].Value?.ToString();
            txtTenTL.Text = row.Cells["TENTL"].Value?.ToString();
            txtMoTa.Text = row.Cells["MOTA"].Value?.ToString();

            _isAdding = false;
            SetControls(false);
        }
    }
}