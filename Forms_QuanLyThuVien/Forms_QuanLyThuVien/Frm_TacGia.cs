using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TacGia : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false; // true = thêm, false = sửa

        public Frm_TacGia()
        {
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ TÁC GIẢ TỰ ĐỘNG ============
        private string GetNextMaTG()
        {
            string nextMaTG = "TG001";
            string sql = "SELECT MAX(MATG) FROM TACGIA";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaTG = result.ToString().Trim();
                        // Đảm bảo mã có prefix "TG" và đủ dài để phân tích
                        if (maxMaTG.StartsWith("TG", StringComparison.OrdinalIgnoreCase) && maxMaTG.Length > 2)
                        {
                            string numberPart = maxMaTG.Substring(2);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaTG = "TG" + number.ToString("D3");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã tác giả tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaTG;
        }
        // ======================================================

        // ====== LOAD FORM ======
        private void Frm_TacGia_Load(object sender, EventArgs e)
        {
            // Thiết lập màu sắc và font chữ
            this.BackColor = Color.GhostWhite;
            dgvTacGia.BackgroundColor = Color.White;
            dgvTacGia.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvTacGia.DefaultCellStyle.SelectionForeColor = Color.White;

            LoadTacGia();
            SetControls(false);

            // Cập nhật font cho controls
            dgvTacGia.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvTacGia.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);

            // Tăng font cho label + button (Bổ sung từ code trước đó của bạn)
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                    c.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                if (c is Button)
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

        // ====== BẬT/TẮT Ô NHẬP ======
        private void SetControls(bool editing)
        {
            // Mã TG luôn bị TẮT nhập thủ công
            txtMaTG.Enabled = false; // <<< ĐÃ SỬA: Luôn tắt nhập thủ công

            txtTenTG.Enabled = editing;
            txtNamSinh.Enabled = editing;
            txtQuocTich.Enabled = editing;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing && dgvTacGia.Rows.Count > 0;
            btnXoa.Enabled = !editing && dgvTacGia.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        private void ClearInputs()
        {
            txtMaTG.Clear();
            txtTenTG.Clear();
            txtNamSinh.Clear();
            txtQuocTich.Clear();
        }

        // ====== LOAD TÁC GIẢ TỪ DB (sp_TacGia_SelectAll) ======
        private void LoadTacGia()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_TacGia_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTacGia.DataSource = dt;
                    lblTongSo.Text = "Tổng số tác giả: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách tác giả: " + ex.Message, "Lỗi");
            }

            FormatGrid();
        }

        private void FormatGrid()
        {
            if (dgvTacGia.Columns.Count == 0) return;

            dgvTacGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (dgvTacGia.Columns.Contains("MATG"))
            {
                dgvTacGia.Columns["MATG"].HeaderText = "Mã TG";
                dgvTacGia.Columns["MATG"].Width = 100;
            }
            if (dgvTacGia.Columns.Contains("TENTG"))
            {
                dgvTacGia.Columns["TENTG"].HeaderText = "Tên Tác giả";
                dgvTacGia.Columns["TENTG"].Width = 250;
            }
            if (dgvTacGia.Columns.Contains("NAMSINH"))
            {
                dgvTacGia.Columns["NAMSINH"].HeaderText = "Năm Sinh";
                dgvTacGia.Columns["NAMSINH"].Width = 120;
            }
            if (dgvTacGia.Columns.Contains("QUOCTICH"))
            {
                dgvTacGia.Columns["QUOCTICH"].HeaderText = "Quốc tịch";
                dgvTacGia.Columns["QUOCTICH"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            dgvTacGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTacGia.ReadOnly = true;
        }

        // ====== NÚT THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControls(true);

            // Tự động tạo mã tác giả
            string nextMaTG = GetNextMaTG();
            if (string.IsNullOrEmpty(nextMaTG))
            {
                SetControls(false); // Hủy thao tác nếu không lấy được mã
                _isAdding = false;
                return;
            }
            txtMaTG.Text = nextMaTG; // <<< ĐÃ SỬA: Gán mã tự động

            txtTenTG.Focus(); // <<< ĐÃ SỬA: Chuyển focus sang Tên tác giả
        }

        // ====== NÚT SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTG.Text))
            {
                MessageBox.Show("Vui lòng chọn tác giả cần sửa!", "Thông báo");
                return;
            }

            _isAdding = false;
            SetControls(true);
            // txtMaTG.Enabled = false; // Dòng này không cần thiết vì đã xử lý trong SetControls
            txtTenTG.Focus();
        }

        // ====== NÚT LƯU (THÊM / SỬA) - DÙNG SP ======
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTG.Text) ||
                string.IsNullOrWhiteSpace(txtTenTG.Text))
            {
                MessageBox.Show("Mã và Tên tác giả không được để trống!", "Thông báo");
                return;
            }

            // Validation NamSinh (INT)
            if (!int.TryParse(txtNamSinh.Text.Trim(), out int namSinh))
            {
                MessageBox.Show("Năm sinh phải là một số nguyên hợp lệ!", "Lỗi nhập liệu");
                txtNamSinh.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = _isAdding ? "sp_TacGia_Insert" : "sp_TacGia_Update";

                    // === SỬ DỤNG ADD() RÕ RÀNG VỚI KIỂU DỮ LIỆU CHÍNH XÁC ===
                    cmd.Parameters.Add("@MaTG", SqlDbType.Char, 5).Value = txtMaTG.Text.Trim();
                    cmd.Parameters.Add("@TenTG", SqlDbType.NVarChar, 100).Value = txtTenTG.Text.Trim();
                    cmd.Parameters.Add("@NamSinh", SqlDbType.Int).Value = namSinh;

                    // Quốc tịch có thể null
                    object qtValue = string.IsNullOrWhiteSpace(txtQuocTich.Text) ? (object)DBNull.Value : txtQuocTich.Text.Trim();
                    cmd.Parameters.Add("@QuocTich", SqlDbType.NVarChar, 50).Value = qtValue;
                    // =========================================================

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                LoadTacGia();
                _isAdding = false;
                SetControls(false);
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi lưu tác giả: ";
                if (sqlex.Number == 2627 || sqlex.Number == 2601) // Lỗi PK/Unique
                {
                    if (_isAdding && sqlex.Message.Contains("PRIMARY KEY"))
                    {
                        errorMessage += "Mã tác giả (MATG) đã tồn tại. Vui lòng thử lại để lấy mã mới.";
                    }
                    else if (sqlex.Message.Contains("UQ_TACGIA_TENTG")) // Giả định có Unique Constraint trên TENTG
                    {
                        errorMessage += "Tên tác giả này đã tồn tại.";
                    }
                    else
                    {
                        errorMessage += "Dữ liệu bạn nhập đã bị trùng lặp.";
                    }
                }
                else if (sqlex.Number == 515) // Lỗi NULL không hợp lệ
                {
                    errorMessage += "Vui lòng nhập đầy đủ các trường bắt buộc (Mã TG, Tên TG, Năm sinh).";
                }
                else if (sqlex.Number == 8152) // Lỗi Truncation
                {
                    errorMessage += "Dữ liệu quá dài so với quy định. Vui lòng kiểm tra lại độ dài Mã TG (5 ký tự) và Tên tác giả.";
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

            this.MaVuaChon = txtMaTG.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        public string MaVuaChon { get; set; }

        // ====== NÚT XÓA - DÙNG SP: sp_TacGia_Delete ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTG.Text))
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa!", "Thông báo");
                return;
            }

            string maTG = txtMaTG.Text.Trim();

            if (MessageBox.Show($"Bạn có chắc muốn xóa tác giả {maTG}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_TacGia_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MaTG", SqlDbType.Char, 5).Value = maTG;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa tác giả thành công!", "Thông báo");
                LoadTacGia();
                ClearInputs();
            }
            // BẮT LỖI SQL ĐỂ XỬ LÝ LỖI KHÓA NGOẠI
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi xóa tác giả: ";
                if (sqlex.Number == 547) // Lỗi Foreign Key Constraint (Khóa Ngoại)
                {
                    errorMessage += "Không thể xóa tác giả này vì đang có sách (SACH) tham chiếu đến nó. Vui lòng xóa/cập nhật các sách liên quan trước.";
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
            LoadTacGia(); // Tải lại dữ liệu gốc
        }

        // ====== NÚT THOÁT ======
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ====== CLICK LÊN LƯỚI TÁC GIẢ ======
        private void dgvTacGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTacGia.CurrentRow == null)
                return;

            DataGridViewRow row = dgvTacGia.CurrentRow;

            txtMaTG.Text = row.Cells["MATG"].Value?.ToString();
            txtTenTG.Text = row.Cells["TENTG"].Value?.ToString();
            txtNamSinh.Text = row.Cells["NAMSINH"].Value?.ToString();
            txtQuocTich.Text = row.Cells["QUOCTICH"].Value?.ToString();

            _isAdding = false;
            SetControls(false);
        }
    }
}