using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_DocGia : Form
    {
        // Connection QL_THUVIEN: Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false;    // true = thêm, false = sửa

        public Frm_DocGia()
        {
            // Phóng to font cho toàn form
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ ĐỘC GIẢ TỰ ĐỘNG ============
        private string GetNextMaDG()
        {
            string nextMaDG = "DG001";
            string sql = "SELECT MAX(MADG) FROM DOCGIA";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaDG = result.ToString().Trim();
                        // Đảm bảo mã có prefix "DG" và đủ dài để phân tích
                        if (maxMaDG.StartsWith("DG", StringComparison.OrdinalIgnoreCase) && maxMaDG.Length > 2)
                        {
                            string numberPart = maxMaDG.Substring(2);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaDG = "DG" + number.ToString("D3");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã độc giả tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaDG;
        }
        // ===================================================

        // ====== LOAD FORM ======
        private void Frm_DocGia_Load(object sender, EventArgs e)
        {
            // combo giới tính
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.SelectedIndex = 0;

            // Màu sắc cơ bản
            this.BackColor = Color.GhostWhite;
            dgvDocGia.BackgroundColor = Color.White;
            dgvDocGia.DefaultCellStyle.BackColor = Color.White;
            dgvDocGia.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvDocGia.DefaultCellStyle.SelectionForeColor = Color.White;

            LoadDocGia();
            SetControls(false);

            // Tăng font cho label + button
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                    c.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                if (c is Button)
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }

            dgvDocGia.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvDocGia.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        }

        // ====== BẬT/TẮT Ô NHẬP ======
        private void SetControls(bool editing)
        {
            // Mã độc giả luôn bị TẮT nhập thủ công
            txtMaDG.Enabled = false; // <<< ĐÃ SỬA: Luôn tắt nhập thủ công

            txtHoTen.Enabled = editing;
            dtpNgaySinh.Enabled = editing;
            cboGioiTinh.Enabled = editing;
            txtDiaChi.Enabled = editing;
            txtSDT.Enabled = editing;
            txtEmail.Enabled = editing;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing && dgvDocGia.Rows.Count > 0;
            btnXoa.Enabled = !editing && dgvDocGia.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        // ====== LOAD ĐỘC GIẢ TỪ DB (gọi PROCEDURE: sp_DocGia_SelectAll) ======
        private void LoadDocGia()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_DocGia_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvDocGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                    dgvDocGia.DataSource = dt;

                    lblTongSo.Text = "Tổng số độc giả: " + dt.Rows.Count;

                    // căn độ rộng cột
                    if (dgvDocGia.Columns.Contains("MADG"))
                        dgvDocGia.Columns["MADG"].Width = 80;
                    if (dgvDocGia.Columns.Contains("HOTEN"))
                        dgvDocGia.Columns["HOTEN"].Width = 170;
                    if (dgvDocGia.Columns.Contains("NGAYSINH"))
                        dgvDocGia.Columns["NGAYSINH"].Width = 100;
                    if (dgvDocGia.Columns.Contains("PHAI"))
                        dgvDocGia.Columns["PHAI"].Width = 60;
                    if (dgvDocGia.Columns.Contains("DIACHI"))
                        dgvDocGia.Columns["DIACHI"].Width = 280;
                    if (dgvDocGia.Columns.Contains("SDT"))
                        dgvDocGia.Columns["SDT"].Width = 110;
                    if (dgvDocGia.Columns.Contains("EMAIL"))
                        dgvDocGia.Columns["EMAIL"].Width = 220;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách độc giả: " + ex.Message, "Lỗi");
            }
        }

        // ====== NÚT THÊM ======
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;

            txtMaDG.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            cboGioiTinh.SelectedIndex = 0;
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            lblTongTienDG.Text = "0 đ";

            SetControls(true);

            // Tự động tạo mã độc giả
            string nextMaDG = GetNextMaDG();
            if (string.IsNullOrEmpty(nextMaDG))
            {
                SetControls(false); // Hủy thao tác nếu không lấy được mã
                _isAdding = false;
                return;
            }
            txtMaDG.Text = nextMaDG; // <<< ĐÃ SỬA: Gán mã tự động
            txtHoTen.Focus(); // <<< ĐÃ SỬA: Chuyển focus sang Họ tên
        }

        // ====== NÚT SỬA ======
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần sửa!", "Thông báo");
                return;
            }

            _isAdding = false;
            SetControls(true);
            // txtMaDG.Enabled = false; // Đã xử lý trong SetControls, bỏ dòng này
        }

        // ====== NÚT LƯU (THÊM / SỬA) - DÙNG SP (ĐÃ FIX LỖI THAM SỐ VÀ XỬ LÝ LỖI SQL) ======
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Mã độc giả (tự động điền) và Họ tên không được để trống!", "Thông báo");
                return;
            }

            // THÊM VALIDATION ĐỘ DÀI CƠ BẢN CHO SDT VÀ EMAIL
            if (txtSDT.Text.Trim().Length > 15)
            {
                MessageBox.Show("Số điện thoại không được vượt quá 15 ký tự.", "Lỗi nhập liệu");
                txtSDT.Focus();
                return;
            }

            if (txtEmail.Text.Trim().Length > 100)
            {
                MessageBox.Show("Email không được vượt quá 100 ký tự.", "Lỗi nhập liệu");
                txtEmail.Focus();
                return;
            }


            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Chọn SP tương ứng
                    cmd.CommandText = _isAdding ? "sp_DocGia_Insert" : "sp_DocGia_Update";

                    // === SỬ DỤNG ADD() RÕ RÀNG VỚI KIỂU DỮ LIỆU CHÍNH XÁC ===
                    // MADG là CHAR(5)
                    cmd.Parameters.Add("@MaDG", SqlDbType.Char, 5).Value = txtMaDG.Text.Trim();

                    // HOTEN là NVARCHAR(100)
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtHoTen.Text.Trim();

                    // NGAYSINH là DATE (Sử dụng SqlDbType.Date)
                    cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtpNgaySinh.Value.Date;

                    // PHAI là NVARCHAR(5)
                    cmd.Parameters.Add("@Phai", SqlDbType.NVarChar, 5).Value = cboGioiTinh.SelectedItem.ToString();

                    // DIACHI là NVARCHAR(200)
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = txtDiaChi.Text.Trim();

                    // SDT là VARCHAR(15)
                    cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 15).Value = txtSDT.Text.Trim();

                    // EMAIL là VARCHAR(100), xử lý giá trị NULL
                    object emailValue = string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = emailValue;
                    // =============================================================

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                // === Vấn đề Load dữ liệu: đảm bảo LoadDocGia() được gọi sau khi lưu thành công ===
                LoadDocGia();
                _isAdding = false;
                SetControls(false);
            }
            // **********************************************
            // XỬ LÝ LỖI SQL CHI TIẾT HƠN
            // **********************************************
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi lưu độc giả: ";
                if (sqlex.Number == 2627 || sqlex.Number == 2601) // Lỗi vi phạm khóa chính/khóa duy nhất (PK/Unique)
                {
                    // Lỗi xảy ra khi thêm mới (isAdding = true)
                    if (_isAdding && sqlex.Message.Contains("PRIMARY KEY"))
                    {
                        errorMessage += "Mã độc giả (MADG) đã tồn tại. Vui lòng kiểm tra và khởi động lại thao tác thêm.";
                    }
                    // Lỗi vi phạm UNIQUE constraint (SDT/EMAIL)
                    else if (sqlex.Message.Contains("UQ_DOCGIA_SDT"))
                    {
                        errorMessage += "Số điện thoại này đã được đăng ký cho độc giả khác.";
                    }
                    else if (sqlex.Message.Contains("UQ_DOCGIA_EMAIL"))
                    {
                        errorMessage += "Email này đã được đăng ký cho độc giả khác.";
                    }
                    else // Lỗi Unique/PK chung khác
                    {
                        errorMessage += "Dữ liệu bạn nhập đã bị trùng lặp (PK/Unique Key). " + sqlex.Message;
                    }
                }
                else if (sqlex.Number == 515) // Lỗi NULL không hợp lệ (ví dụ: HOTEN là NOT NULL)
                {
                    errorMessage += "Vui lòng nhập đầy đủ các trường bắt buộc (không được để trống).";
                }
                else if (sqlex.Number == 242 || sqlex.Number == 241) // Lỗi chuyển đổi kiểu dữ liệu (ngày tháng)
                {
                    errorMessage += "Lỗi chuyển đổi dữ liệu. Hãy kiểm tra định dạng Ngày Sinh.";
                }
                else if (sqlex.Number == 8152) // String or binary data would be truncated
                {
                    errorMessage += "Dữ liệu quá dài so với quy định. Vui lòng kiểm tra lại độ dài các trường (Họ tên, Địa chỉ, SĐT, Email).";
                }
                else // Lỗi SQL khác
                {
                    errorMessage += sqlex.Message;
                }

                MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // **********************************************
            catch (Exception ex)
            {
                // Lỗi hệ thống khác
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== NÚT XÓA - DÙNG SP: sp_DocGia_Delete (ĐÃ FIX LỖI THAM SỐ) ======
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa độc giả này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_DocGia_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // SỬ DỤNG ADD() RÕ RÀNG CHO CHAR(5)
                    cmd.Parameters.Add("@MaDG", SqlDbType.Char, 5).Value = txtMaDG.Text.Trim();

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa độc giả thành công!", "Thông báo");
                LoadDocGia();
                lblTongTienDG.Text = "0 đ";
            }
            // BẮT LỖI SQL ĐỂ XỬ LÝ LỖI KHÓA NGOẠI
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi xóa độc giả: ";
                if (sqlex.Number == 547) // Lỗi Foreign Key Constraint (Khóa Ngoại)
                {
                    errorMessage += "Không thể xóa độc giả này vì họ đang có dữ liệu liên quan (ví dụ: Phiếu Mượn, Hóa Đơn). Vui lòng xóa các dữ liệu liên quan trước.";
                }
                else
                {
                    errorMessage += sqlex.Message;
                }
                MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Lỗi hệ thống khác
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== NÚT HỦY ======
        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            SetControls(false);
        }

        // ====== NÚT THOÁT ======
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ====== CLICK LÊN LƯỚI ĐỘC GIẢ ======
        private void dgvDocGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDocGia.CurrentRow == null)
                return;

            DataGridViewRow row = dgvDocGia.CurrentRow;

            txtMaDG.Text = row.Cells["MADG"].Value?.ToString();
            txtHoTen.Text = row.Cells["HOTEN"].Value?.ToString();

            if (DateTime.TryParse(row.Cells["NGAYSINH"].Value?.ToString(), out DateTime ns))
                dtpNgaySinh.Value = ns;

            // Đảm bảo item được chọn nếu giá trị không phải null
            string phai = row.Cells["PHAI"].Value?.ToString();
            if (!string.IsNullOrEmpty(phai))
            {
                cboGioiTinh.SelectedItem = phai;
            }

            txtDiaChi.Text = row.Cells["DIACHI"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();
            txtEmail.Text = row.Cells["EMAIL"].Value?.ToString();

            _isAdding = false;
            SetControls(false);

            // Tự động cập nhật tổng tiền khi chọn độc giả
            try
            {
                decimal tong = GetTongTienTheoDocGia(txtMaDG.Text.Trim());
                lblTongTienDG.Text = tong.ToString("#,##0") + " đ";
            }
            catch
            {
                lblTongTienDG.Text = "Lỗi";
                // Có thể bỏ qua việc hiển thị lỗi chi tiết cho trải nghiệm người dùng tốt hơn
            }
        }

        // ====== FUNCTION: GỌI fn_TongTienTheoDocGia ======
        private decimal GetTongTienTheoDocGia(string maDG)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT dbo.fn_TongTienTheoDocGia(@MADG)", conn))
            {
                cmd.CommandType = CommandType.Text;

                // SỬ DỤNG ADD() RÕ RÀNG CHO CHAR(5) TRONG DB
                cmd.Parameters.Add("@MADG", SqlDbType.Char, 5).Value = maDG;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToDecimal(result);
            }
        }

        // ====== NÚT XEM TỔNG TIỀN HÓA ĐƠN (GỌI FUNCTION) ======
        private void btnTongTienDG_Click(object sender, EventArgs e)
        {
            string maDG = txtMaDG.Text.Trim();

            if (string.IsNullOrEmpty(maDG))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn mã độc giả.",
                                 "Thông báo",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal tong = GetTongTienTheoDocGia(maDG);
                lblTongTienDG.Text = tong.ToString("#,##0") + " đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính tổng tiền hóa đơn: " + ex.Message,
                                 "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}