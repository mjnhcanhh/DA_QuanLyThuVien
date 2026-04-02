using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_NhanVien : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false;    // true = Thêm, false = Sửa

        public Frm_NhanVien()
        {
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();

            // Gán sự kiện SelectedIndexChanged cho cboChucVuNV (đã thay đổi trong Designer)
            this.cboChucVuNV.SelectedIndexChanged += new System.EventHandler(this.cboChucVuNV_SelectedIndexChanged);
        }

        // ============ HÀM LẤY MÃ NHÂN VIÊN TỰ ĐỘNG ============
        private string GetNextMaNV()
        {
            string nextMaNV = "NV001";
            string sql = "SELECT MAX(MANV) FROM NHANVIEN";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaNV = result.ToString().Trim();
                        if (maxMaNV.StartsWith("NV", StringComparison.OrdinalIgnoreCase) && maxMaNV.Length > 2)
                        {
                            string numberPart = maxMaNV.Substring(2);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaNV = "NV" + number.ToString("D3");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã nhân viên tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaNV;
        }
        // ===================================================

        // ============ HÀM TÍNH LƯƠNG THEO CHỨC VỤ ============
        private decimal GetLuongByChucVu(string chucVu)
        {
            // Dữ liệu giả định. Bạn có thể thay thế bằng logic truy vấn CSDL
            switch (chucVu.Trim())
            {
                case "Quản lý":
                    return 20000000;
                case "Thủ thư chính":
                    return 15000000;
                case "Thủ thư":
                    return 10000000;
                default:
                    return 7000000; // Mức lương cơ bản
            }
        }
        // ===================================================

        // ============ HÀM ĐIỀN DỮ LIỆU VÀO COMBOBOX CHỨC VỤ ============
        private void LoadChucVu()
        {
            cboChucVuNV.Items.Clear();
            cboChucVuNV.Items.Add("Quản lý");
            cboChucVuNV.Items.Add("Thủ thư chính");
            cboChucVuNV.Items.Add("Thủ thư");
            cboChucVuNV.SelectedIndex = 0;
        }

        // ====== LOAD FORM ======
        private void Frm_NhanVien_Load(object sender, EventArgs e)
        {
            // combobox giới tính
            cboPhaiNV.Items.Clear();
            cboPhaiNV.Items.Add("Nam");
            cboPhaiNV.Items.Add("Nữ");
            cboPhaiNV.SelectedIndex = 0;

            // Load chức vụ (cboChucVuNV)
            LoadChucVu();

            // màu nền giống form độc giả
            this.BackColor = Color.GhostWhite;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.DefaultCellStyle.BackColor = Color.White;
            dgvNhanVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvNhanVien.DefaultCellStyle.SelectionForeColor = Color.White;

            LoadNhanVien();
            SetControlsNV(false);
            FormatGrid();

            // tăng font
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                    c.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                if (c is Button)
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }

            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvNhanVien.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        }

        // ====== BẬT/TẮT Ô NHẬP ======
        private void SetControlsNV(bool editing)
        {
            // Mã NV tự động điền (luôn tắt)
            txtMaNV.Enabled = false;

            txtHoTenNV.Enabled = editing;
            cboPhaiNV.Enabled = editing;
            cboChucVuNV.Enabled = editing; // Chức vụ là ComboBox (đã thay đổi)
            dtNgayVaoNV.Enabled = editing;

            // Lương tự động điền (luôn tắt)
            txtLuongNV.Enabled = false;

            btnLuuNV.Enabled = editing;
            btnHuyNV.Enabled = editing;

            btnThemNV.Enabled = !editing;
            btnSuaNV.Enabled = !editing && dgvNhanVien.Rows.Count > 0;
            btnXoaNV.Enabled = !editing && dgvNhanVien.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        private void ClearInputs()
        {
            txtMaNV.Clear();
            txtHoTenNV.Clear();

            // Xóa/reset chức vụ và lương
            cboChucVuNV.SelectedIndex = -1;
            txtLuongNV.Clear();

            if (cboPhaiNV.Items.Count > 0)
                cboPhaiNV.SelectedIndex = 0;
            dtNgayVaoNV.Value = DateTime.Today;
        }

        // ====== LOAD NHÂN VIÊN (DÙNG SP) ======
        private void LoadNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_NhanVien_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                        dgvNhanVien.DataSource = dt;
                        lblTongSoNV.Text = "Tổng số nhân viên: " + dt.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message, "Lỗi");
            }
            FormatGrid();
        }

        private void FormatGrid()
        {
            if (dgvNhanVien.Columns.Count == 0) return;

            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (dgvNhanVien.Columns.Contains("MANV"))
                dgvNhanVien.Columns["MANV"].Width = 80;
            if (dgvNhanVien.Columns.Contains("HOTEN"))
                dgvNhanVien.Columns["HOTEN"].Width = 180;
            if (dgvNhanVien.Columns.Contains("PHAI"))
                dgvNhanVien.Columns["PHAI"].Width = 60;
            if (dgvNhanVien.Columns.Contains("CHUCVU"))
                dgvNhanVien.Columns["CHUCVU"].Width = 160;
            if (dgvNhanVien.Columns.Contains("NGAYVAOLAM"))
                dgvNhanVien.Columns["NGAYVAOLAM"].Width = 110;
            if (dgvNhanVien.Columns.Contains("LUONG"))
                dgvNhanVien.Columns["LUONG"].Width = 120;

            dgvNhanVien.Columns["MANV"].HeaderText = "Mã NV";
            dgvNhanVien.Columns["HOTEN"].HeaderText = "Họ tên";
            dgvNhanVien.Columns["PHAI"].HeaderText = "Phái";
            dgvNhanVien.Columns["CHUCVU"].HeaderText = "Chức vụ";
            dgvNhanVien.Columns["NGAYVAOLAM"].HeaderText = "Ngày vào làm";
            dgvNhanVien.Columns["LUONG"].HeaderText = "Lương";

            dgvNhanVien.Columns["LUONG"].DefaultCellStyle.Format = "N0";

            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.ReadOnly = true;
        }

        // ====== CLICK LÊN DÒNG TRÊN LƯỚI ======
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhanVien.CurrentRow == null) return;

            DataGridViewRow row = dgvNhanVien.CurrentRow;

            txtMaNV.Text = row.Cells["MANV"].Value?.ToString();
            txtHoTenNV.Text = row.Cells["HOTEN"].Value?.ToString();
            cboPhaiNV.Text = row.Cells["PHAI"].Value?.ToString();

            // Xử lý Chức vụ
            cboChucVuNV.Text = row.Cells["CHUCVU"].Value?.ToString();

            if (DateTime.TryParse(row.Cells["NGAYVAOLAM"].Value?.ToString(), out DateTime ngayVao))
                dtNgayVaoNV.Value = ngayVao;

            // Xử lý Lương
            if (decimal.TryParse(row.Cells["LUONG"].Value?.ToString(), out decimal luong))
            {
                txtLuongNV.Text = luong.ToString("N0");
            }
            else
            {
                txtLuongNV.Text = row.Cells["LUONG"].Value?.ToString();
            }


            _isAdding = false;
            SetControlsNV(false);
        }

        // ====== SỰ KIỆN KHI CHỨC VỤ THAY ĐỔI (TỰ ĐỘNG ĐIỀN LƯƠNG) ======
        private void cboChucVuNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra chỉ chạy khi đang ở chế độ thêm/sửa
            if (!_isAdding && !btnSuaNV.Enabled) return;

            ComboBox cbo = (ComboBox)sender;
            string selectedChucVu = cbo.Text;
            decimal luong = GetLuongByChucVu(selectedChucVu);

            // Định dạng tiền tệ và điền vào txtLuongNV
            txtLuongNV.Text = luong.ToString("N0");
        }

        // ====== NÚT THÊM ======
        private void btnThemNV_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControlsNV(true);

            // 1. Tự động tạo Mã NV
            string nextMaNV = GetNextMaNV();
            if (string.IsNullOrEmpty(nextMaNV))
            {
                SetControlsNV(false);
                _isAdding = false;
                return;
            }
            txtMaNV.Text = nextMaNV;

            // 2. Tự động điền Lương cho chức vụ mặc định
            cboChucVuNV.SelectedIndex = 0; // Chọn giá trị mặc định (sẽ kích hoạt SelectedIndexChanged)
            cboChucVuNV.Focus();
        }

        // ====== NÚT SỬA ======
        private void btnSuaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo");
                return;
            }

            _isAdding = false;
            SetControlsNV(true);
        }

        // ====== NÚT LƯU (THÊM / SỬA) - DÙNG SP ======
        private void btnLuuNV_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoTenNV.Text.Trim();
            string chucVu = cboChucVuNV.Text.Trim();

            // Loại bỏ dấu phân cách (,) để parse số
            string luongText = txtLuongNV.Text.Trim().Replace(".", "").Replace(",", "");

            if (string.IsNullOrWhiteSpace(maNV) ||
                string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(chucVu) ||
                string.IsNullOrWhiteSpace(luongText))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin (Mã NV, Họ tên, Chức vụ, Lương).", "Thông báo");
                return;
            }

            if (!decimal.TryParse(luongText, out decimal luong))
            {
                MessageBox.Show("Lương không hợp lệ. Vui lòng kiểm tra lại.", "Thông báo");
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                // Chọn Stored Procedure
                cmd.CommandText = _isAdding ? "sp_NhanVien_Insert" : "sp_NhanVien_Update";
                cmd.CommandType = CommandType.StoredProcedure;

                // Tham số truyền vào
                cmd.Parameters.Add("@MANV", SqlDbType.Char, 5).Value = maNV;
                cmd.Parameters.Add("@HOTEN", SqlDbType.NVarChar, 100).Value = hoTen;
                cmd.Parameters.Add("@PHAI", SqlDbType.NVarChar, 5).Value = cboPhaiNV.Text;
                cmd.Parameters.Add("@CHUCVU", SqlDbType.NVarChar, 50).Value = chucVu;
                cmd.Parameters.Add("@NGAYVAOLAM", SqlDbType.Date).Value = dtNgayVaoNV.Value.Date;
                cmd.Parameters.Add("@LUONG", SqlDbType.Money).Value = luong;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                    LoadNhanVien();
                    SetControlsNV(false);
                    _isAdding = false;
                }
                catch (SqlException sqlex)
                {
                    string errorMessage = "Lỗi khi lưu nhân viên: ";
                    if (sqlex.Number == 2627 || sqlex.Number == 2601)
                    {
                        errorMessage += "Mã nhân viên đã tồn tại hoặc dữ liệu bị trùng lặp.";
                    }
                    else if (sqlex.Number == 515)
                    {
                        errorMessage += "Vui lòng nhập đầy đủ các trường bắt buộc.";
                    }
                    else
                    {
                        errorMessage += sqlex.Message;
                    }
                    MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi");
                }
            }
        }

        // ====== NÚT XÓA - DÙNG SP ======
        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_NhanVien_Delete", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MANV", SqlDbType.Char, 5).Value = txtMaNV.Text.Trim(); // Sửa lại kiểu tham số

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa nhân viên!", "Thông báo");
                    LoadNhanVien();
                    ClearInputs();
                }
                catch (SqlException sqlex)
                {
                    string errorMessage = "Lỗi khi xóa nhân viên: ";
                    if (sqlex.Number == 547)
                    {
                        errorMessage += "Không thể xóa nhân viên này vì họ đang có dữ liệu liên quan (ví dụ: Phiếu Mượn). Vui lòng xóa các dữ liệu liên quan trước.";
                    }
                    else
                    {
                        errorMessage += sqlex.Message;
                    }
                    MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi");
                }
            }
        }

        // ====== NÚT HỦY ======
        private void btnHuyNV_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            SetControlsNV(false);
        }

        // ====== NÚT THOÁT ======
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}