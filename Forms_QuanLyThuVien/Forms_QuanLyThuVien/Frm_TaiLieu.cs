using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TaiLieu : Form
    {
        // Đọc chuỗi kết nối từ App.config thay vì hardcode
        private readonly string _connectionString =
      ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false;

        public Frm_TaiLieu()
        {
            // phóng to chữ nhẹ
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ SÁCH TỰ ĐỘNG ============
        private string GetNextMaSach()
        {
            string nextMaSach = "S0001";
            string sql = "SELECT MAX(MASACH) FROM SACH";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaSach = result.ToString().Trim();
                        if (maxMaSach.StartsWith("S", StringComparison.OrdinalIgnoreCase) && maxMaSach.Length > 1)
                        {
                            string numberPart = maxMaSach.Substring(1);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaSach = "S" + number.ToString("D4");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã sách tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaSach;
        }

        // ===================================================

        // ============ HÀM TẢI DỮ LIỆU CHUNG CHO COMBOBOX ============
        private void LoadComboBoxData(ComboBox comboBox, string tableName, string valueMember, string displayMember, string selectedValue = null)
        {
            string sql = $"SELECT {valueMember}, {displayMember} FROM {tableName}";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox.DataSource = dt;
                    comboBox.ValueMember = valueMember;
                    comboBox.DisplayMember = displayMember;

                    if (!string.IsNullOrEmpty(selectedValue))
                    {
                        comboBox.SelectedValue = selectedValue;
                    }
                    else
                    {
                        comboBox.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu cho {tableName}: {ex.Message}");
            }
        }

        // --- XỬ LÝ CLICK MÃ THỂ LOẠI ---
        private void btnMoTL_Click(object sender, EventArgs e)
        {
            using (Frm_TheLoai frm = new Frm_TheLoai())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // "Lấy dữ liệu của cái đó": Lấy MaVuaChon từ Form con và gán lại ComboBox
                    LoadComboBoxData(cboMaTL, "THELOAI", "MATL", "MATL", frm.MaVuaChon);
                }
            }
        }

        // --- SỰ KIỆN NHẤN NÚT DẤU BA CHẤM MỞ FORM TÁC GIẢ ---
        private void btnMoTG_Click(object sender, EventArgs e)
        {
            using (Frm_TacGia frm = new Frm_TacGia())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadComboBoxData(cboMaTG, "TACGIA", "MATG", "MATG", frm.MaVuaChon);
                }
            }
        }

        // --- SỰ KIỆN NHẤN NÚT DẤU BA CHẤM MỞ FORM NHÀ XUẤT BẢN ---
        private void btnMoNXB_Click(object sender, EventArgs e)
        {
            using (Frm_NhaXuatBan frm = new Frm_NhaXuatBan())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadComboBoxData(cboMaNXB, "NHAXUATBAN", "MANXB", "MANXB", frm.MaVuaChon);
                }
            }
        }


        private void Frm_TaiLieu_Load(object sender, EventArgs e)
        {
            // màu nền giống form khác
            this.BackColor = Color.GhostWhite;
            dgvTaiLieu.BackgroundColor = Color.White;
            dgvTaiLieu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvTaiLieu.DefaultCellStyle.SelectionForeColor = Color.White;

            // Load dữ liệu cho các ComboBox
            LoadComboBoxData(cboMaTL, "THELOAI", "MATL", "MATL");
            LoadComboBoxData(cboMaTG, "TACGIA", "MATG", "MATG");
            LoadComboBoxData(cboMaNXB, "NHAXUATBAN", "MANXB", "MANXB");
            LoadComboBoxData(cboMaKho, "KHO", "MAKHO", "MAKHO");

            LoadTaiLieu();
            SetControls(false);

            // chỉnh font cho grid
            dgvTaiLieu.ColumnHeadersDefaultCellStyle.Font =
        new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTaiLieu.DefaultCellStyle.Font =
              new Font("Segoe UI", 10F, FontStyle.Regular);

            FormatGrid();
        }

        // Bật/tắt ô nhập
        private void SetControls(bool editing)
        {
            // Mã Sách tự động điền (luôn tắt)
            txtMaSach.Enabled = false;

            txtTenSach.Enabled = editing;
            txtNamXB.Enabled = editing;

            // Giá và Số lượng có thể nhập
            txtGia.Enabled = editing;
            txtSoLuong.Enabled = editing;

            // Mã Thể loại và Kho được chọn thủ công
            cboMaTL.Enabled = editing;
            cboMaKho.Enabled = editing;

            // Mã Tác giả và NXB được tự động điền (người dùng không chỉnh sửa)
            cboMaTG.Enabled = false;
            cboMaNXB.Enabled = false;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            cboMaTL.Enabled = editing;
            cboMaTG.Enabled = editing;
            cboMaNXB.Enabled = editing;
            cboMaKho.Enabled = editing;

            btnMoTL.Enabled = editing;
            btnMoTG.Enabled = editing;
            btnMoNXB.Enabled = editing;

            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing && dgvTaiLieu.Rows.Count > 0;
            btnXoa.Enabled = !editing && dgvTaiLieu.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        // Load dữ liệu từ proc
        private void LoadTaiLieu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Sach_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTaiLieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                    dgvTaiLieu.DataSource = dt;

                    lblTongSo.Text = "Tổng số tài liệu: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                // Gán DataSource là null nếu load lỗi để tránh crash khi format grid
                dgvTaiLieu.DataSource = null;
                lblTongSo.Text = "Tổng số tài liệu: 0";
                MessageBox.Show("Lỗi khi tải danh sách tài liệu: " + ex.Message, "Lỗi");
            }
        }

        private void FormatGrid()
        {
            if (dgvTaiLieu.Columns.Count == 0) return;

            dgvTaiLieu.Columns["MASACH"].HeaderText = "Mã TL";
            dgvTaiLieu.Columns["TENSACH"].HeaderText = "Tên tài liệu";
            dgvTaiLieu.Columns["NAMXB"].HeaderText = "Năm XB";
            dgvTaiLieu.Columns["GIA"].HeaderText = "Giá";
            dgvTaiLieu.Columns["SOLUONG"].HeaderText = "Số lượng";
            dgvTaiLieu.Columns["MATL"].HeaderText = "Mã TL";
            dgvTaiLieu.Columns["MATG"].HeaderText = "Mã TG";
            dgvTaiLieu.Columns["MANXB"].HeaderText = "Mã NXB";
            dgvTaiLieu.Columns["MAKHO"].HeaderText = "Mã kho";

            dgvTaiLieu.Columns["MASACH"].Width = 70;
            dgvTaiLieu.Columns["TENSACH"].Width = 220;
            dgvTaiLieu.Columns["NAMXB"].Width = 70;
            dgvTaiLieu.Columns["GIA"].Width = 90;
            dgvTaiLieu.Columns["GIA"].DefaultCellStyle.Format = "N0"; // Định dạng tiền tệ
            dgvTaiLieu.Columns["SOLUONG"].Width = 80;
            dgvTaiLieu.Columns["MATL"].Width = 70;
            dgvTaiLieu.Columns["MATG"].Width = 70;
            dgvTaiLieu.Columns["MANXB"].Width = 70;
            dgvTaiLieu.Columns["MAKHO"].Width = 70;
        }

        // ===== NÚT THÊM =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;

            // Xóa và điền Mã Sách tự động
            string nextMaSach = GetNextMaSach();
            if (string.IsNullOrEmpty(nextMaSach))
            {
                SetControls(false);
                _isAdding = false;
                return;
            }
            txtMaSach.Text = nextMaSach;

            txtTenSach.Clear();
            txtNamXB.Clear();
            txtGia.Clear();
            txtSoLuong.Clear();

            // Reset các ComboBox
            cboMaTL.SelectedIndex = -1;
            cboMaTG.SelectedIndex = -1;
            cboMaNXB.SelectedIndex = -1;
            cboMaKho.SelectedIndex = -1;

            SetControls(true);
            txtTenSach.Focus(); // Bắt đầu từ Tên sách
        }

        // ===== SỰ KIỆN CHỌN MÃ KHO (Không làm gì đặc biệt, chỉ giữ lại để người dùng có thể tùy chỉnh) =====
        private void cboMaKho_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Logic tùy chỉnh nếu cần xử lý khi thay đổi kho
        }


        // click grid -> đổ dữ liệu
        private void dgvTaiLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTaiLieu.CurrentRow == null)
                return;

            DataGridViewRow row = dgvTaiLieu.CurrentRow;

            txtMaSach.Text = row.Cells["MASACH"].Value?.ToString();
            txtTenSach.Text = row.Cells["TENSACH"].Value?.ToString();
            txtNamXB.Text = row.Cells["NAMXB"].Value?.ToString();

            // Định dạng lại giá trị tiền tệ
            if (row.Cells["GIA"].Value != DBNull.Value)
            {
                txtGia.Text = string.Format("{0:N0}", row.Cells["GIA"].Value);
            }
            else
            {
                txtGia.Clear();
            }

            txtSoLuong.Text = row.Cells["SOLUONG"].Value?.ToString();

            // Đổ dữ liệu vào ComboBox bằng SelectedValue
            cboMaTL.SelectedValue = row.Cells["MATL"].Value?.ToString();
            cboMaTG.SelectedValue = row.Cells["MATG"].Value?.ToString();
            cboMaNXB.SelectedValue = row.Cells["MANXB"].Value?.ToString();
            cboMaKho.SelectedValue = row.Cells["MAKHO"].Value?.ToString();

            _isAdding = false;
            SetControls(false);
        }

        // ===== NÚT LƯU (SỬ DỤNG ADD() RÕ RÀNG VÀ XỬ LÝ LỖI SQL) =====
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Lấy giá trị từ ComboBox
            string maTL = cboMaTL.SelectedValue?.ToString();
            string maTG = cboMaTG.SelectedValue?.ToString();
            string maNXB = cboMaNXB.SelectedValue?.ToString();
            string maKho = cboMaKho.SelectedValue?.ToString();


            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
              string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                      string.IsNullOrWhiteSpace(maTL) ||
                      string.IsNullOrWhiteSpace(maTG) ||
                      string.IsNullOrWhiteSpace(maNXB) ||
                      string.IsNullOrWhiteSpace(maKho))
            {
                MessageBox.Show("Mã tài liệu, Tên tài liệu, Thể loại, Tác giả, NXB và Kho không được để trống!",
                        "Thông báo");
                return;
            }

            // Validation và Parse số
            if (!int.TryParse(txtNamXB.Text.Trim(), out int nam))
            {
                MessageBox.Show("Năm xuất bản phải là số hợp lệ!", "Thông báo");
                txtNamXB.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong))
            {
                MessageBox.Show("Số lượng phải là số hợp lệ!", "Thông báo");
                txtSoLuong.Focus();
                return;
            }

            // Xử lý giá trị tiền tệ (dùng Decimal.TryParse)
            string giaText = txtGia.Text.Trim().Replace(".", "").Replace(",", ""); // Loại bỏ dấu phẩy/chấm (nếu có)
            if (!decimal.TryParse(giaText, out decimal gia))
            {
                MessageBox.Show("Giá phải là số tiền hợp lệ!", "Thông báo");
                txtGia.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = _isAdding ? "sp_Sach_Insert" : "sp_Sach_Update";

                    // === SỬ DỤNG ADD() RÕ RÀNG ĐỂ TRÁNH LỖI TRUNCATION (CHAR/NCHAR) ===
                    cmd.Parameters.Add("@MaSach", SqlDbType.Char, 5).Value = txtMaSach.Text.Trim();
                    cmd.Parameters.Add("@TenSach", SqlDbType.NVarChar, 200).Value = txtTenSach.Text.Trim();
                    cmd.Parameters.Add("@NamXB", SqlDbType.Int).Value = nam;
                    cmd.Parameters.Add("@Gia", SqlDbType.Money).Value = gia;
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;

                    // Các mã khóa ngoại (lấy từ SelectedValue của ComboBox)
                    cmd.Parameters.Add("@MaTL", SqlDbType.Char, 5).Value = maTL;
                    cmd.Parameters.Add("@MaTG", SqlDbType.Char, 5).Value = maTG;
                    cmd.Parameters.Add("@MaNXB", SqlDbType.Char, 5).Value = maNXB;
                    cmd.Parameters.Add("@MaKho", SqlDbType.Char, 5).Value = maKho;
                    // =================================================================

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                LoadTaiLieu();
                _isAdding = false;
                SetControls(false);
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi lưu tài liệu: ";
                if (sqlex.Number == 2627 || sqlex.Number == 2601) // Lỗi PK/Unique
                {
                    errorMessage += "Mã tài liệu (MASACH) đã tồn tại.";
                }
                else if (sqlex.Number == 547) // Lỗi Khóa Ngoại (Foreign Key)
                {
                    errorMessage += "Mã Thể loại, Tác giả, NXB, hoặc Kho không tồn tại trong hệ thống. (Lỗi 547)";
                }
                else if (sqlex.Number == 8152) // Lỗi Truncation
                {
                    errorMessage += "Dữ liệu quá dài so với quy định (ví dụ: Mã tài liệu phải là 5 ký tự). (Lỗi 8152)";
                }
                else
                {
                    errorMessage += sqlex.Message;
                }
                MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi hệ thống");
            }
        }

        // ===== NÚT SỬA =====
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn tài liệu cần sửa!", "Thông báo");
                return;
            }

            _isAdding = false;
            SetControls(true);
            txtMaSach.Enabled = false; // không cho sửa mã
        }

        // ===== NÚT XÓA (SỬ DỤNG SP sp_Sach_Delete VÀ XỬ LÝ LỖI) =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiLieu.CurrentRow == null || string.IsNullOrWhiteSpace(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn tài liệu cần xóa!", "Thông báo");
                return;
            }

            string maSach = txtMaSach.Text.Trim();

            if (MessageBox.Show($"Bạn có chắc muốn xóa sách {maSach}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Sach_Delete", conn)) // Giả định có SP DELETE
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Tham số MASACH là CHAR(5)
                    cmd.Parameters.Add("@MaSach", SqlDbType.Char, 5).Value = maSach;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Đã xóa sách thành công!", "Thông báo");

                LoadTaiLieu(); // load lại lưới sau khi xóa
                txtMaSach.Clear();
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Không thể xóa sách: ";

                if (sqlex.Number == 547) // Lỗi Khóa Ngoại (Foreign Key)
                {
                    errorMessage += "Tài liệu này đang được sử dụng trong Phiếu Mượn hoặc Chi tiết Hóa đơn. Vui lòng xóa các giao dịch liên quan trước. (Lỗi 547)";
                }
                else if (sqlex.Message.Contains("trg_KhongXoaSachDaBan")) // Bắt lỗi từ INSTEAD OF TRIGGER
                {
                    errorMessage = sqlex.Message; // Hiển thị thông báo do trigger tự bắn ra
                }
                else
                {
                    errorMessage += sqlex.Message;
                }

                MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                LoadTaiLieu(); // Đảm bảo refresh lại lưới kể cả khi xóa thất bại (để reset trạng thái)
            }
        }


        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            SetControls(false);
        }

        private void btnMoTheLoai_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form Thể Loại (Thay Frm_TheLoai bằng tên class form của bạn)
            using (Frm_TheLoai frmTL = new Frm_TheLoai())
            {
                // 2. Hiển thị dưới dạng Dialog để người dùng nhập xong mới quay lại được form này
                if (frmTL.ShowDialog() == DialogResult.OK)
                {
                    // 3. Sau khi đóng form Thể Loại, load lại dữ liệu để cập nhật bản ghi mới (nếu có)
                    LoadComboBoxData(cboMaTL, "THELOAI", "MATL", "MATL");

                    // Tùy chọn: Nếu form Thể Loại có thuộc tính trả về Mã vừa tạo, bạn có thể gán nó luôn
                    // cboMaTL.SelectedValue = frmTL.MaMoiVuaTao;
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}