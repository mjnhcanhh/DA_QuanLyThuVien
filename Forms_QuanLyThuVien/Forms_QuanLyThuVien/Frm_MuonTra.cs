using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Configuration;
using System.Linq; // Cần thiết cho việc tìm kiếm trong DataTable

namespace Forms_QuanLyThuVien
{
    public partial class Frm_MuonTra : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private bool _isAdding = false; // đang ở chế độ thêm phiếu mượn
        // private string _actualMaSach = ""; // ĐÃ LOẠI BỎ: Không còn dùng cho đa sách

        // BIẾN MỚI: Dùng để lưu trữ danh sách sách (MaSach và SoLuong) cho phiếu mượn mới
        private DataTable _selectedBooksDt;

        public Frm_MuonTra()
        {
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ PHIẾU MƯỢN TỰ ĐỘNG ============
        private string GetNextMaPM()
        {
            string nextMaPM = "PM001";
            string sql = "SELECT MAX(MAPM) FROM PHIEUMUON";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaPM = result.ToString().Trim();
                        // Đảm bảo xử lý đúng định dạng PM001, PM010, PM100, ...
                        if (maxMaPM.StartsWith("PM"))
                        {
                            string numberPart = maxMaPM.Substring(2);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                // Sử dụng D3 để đảm bảo 3 chữ số (ví dụ: 1 -> 001)
                                nextMaPM = "PM" + number.ToString("D3");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã phiếu mượn tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaPM;
        }

        // ============ HÀM TỰ ĐỘNG LẤY MÃ ĐỘC GIẢ ============
        private string GetMaDGForNewLoan(string maSach)
        {
            // Trong hệ thống thực tế, Mã Độc giả phải được chọn thông qua một form tìm kiếm hoặc nhập liệu riêng biệt.
            // TẠM THỜI GÁN MÃ ĐỘC GIẢ MẪU ĐỂ DEMO
            MessageBox.Show("Mã Độc giả đã được tự động điền (MaDG mẫu: DG001). Vui lòng sửa lại hàm GetMaDGForNewLoan() để lấy Mã Độc giả thực tế.", "Cảnh báo");
            return "DG001";
        }
        // ====================================================================

        private void Frm_MuonTra_Load(object sender, EventArgs e)
        {
            // Khởi tạo DataTable để lưu danh sách sách mượn
            _selectedBooksDt = new DataTable();
            _selectedBooksDt.Columns.Add("MASACH", typeof(string));
            _selectedBooksDt.Columns.Add("SOLUONG", typeof(int));


            // cấu hình lưới
            dgvMuonTra.AutoGenerateColumns = true;
            dgvMuonTra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMuonTra.ReadOnly = true;
            dgvMuonTra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuonTra.MultiSelect = false;

            // combo Tình trạng
            cboTinhTrang.Items.Add("Bình thường");
            cboTinhTrang.Items.Add("Rách nhẹ bìa");
            cboTinhTrang.Items.Add("Bị ướt nhẹ");
            cboTinhTrang.Items.Add("Mất trang");
            cboTinhTrang.Items.Add("Trả trễ 1 ngày");
            cboTinhTrang.Items.Add("Trả trễ 3 ngày");
            cboTinhTrang.Items.Add("Bìa bong nhẹ");
            cboTinhTrang.Items.Add("Có nhiều ghi chú bút chì");
            cboTinhTrang.Items.Add("Rách nhiều, khó sử dụng");
            cboTinhTrang.Items.Add("Mất sách");
            cboTinhTrang.Items.Add("Rách nát");
            cboTinhTrang.SelectedIndex = 0;

            rbTimTheoMaDG.Checked = true;

            SetControls(false);
            LoadMuonTra();
        }

        // Bật / tắt control theo trạng thái
        private void SetControls(bool editing)
        {
            // Khi thêm phiếu mượn
            txtMaPM.Enabled = false; // Tắt Mã PM (vì đã tự động tạo)
            txtMaDG.Enabled = false; // Tắt Mã Độc giả (được điền tự động khi chọn sách)
            txtMaNV.Enabled = editing;
            txtMaSach.Enabled = false; // Tắt Tên Sách/Mã Sách (chỉ hiển thị)
            btnChonSach.Enabled = editing; // BẬT/TẮT nút chọn sách khi thêm/sửa

            dtpNgayMuon.Enabled = editing;
            dtpHanTra.Enabled = editing;

            // Ngày trả & tình trạng chỉ dùng khi trả sách
            dtpNgayTra.Enabled = !editing;
            cboTinhTrang.Enabled = !editing;

            btnThem.Enabled = !editing;
            btnTraSach.Enabled = !editing;   // chỉ thao tác trên phiếu đã có
            btnHoanTac.Enabled = !editing;
            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;
        }

        private void ClearInputs()
        {
            txtMaPM.Clear();
            txtMaDG.Clear();
            txtMaNV.Clear();

            // Xóa danh sách sách đã chọn và cập nhật hiển thị
            _selectedBooksDt.Clear();
            txtMaSach.Text = "(Chưa chọn tài liệu)";

            dtpNgayMuon.Value = DateTime.Today;
            dtpHanTra.Value = DateTime.Today.AddDays(7);
            dtpNgayTra.Value = DateTime.Today;

            cboTinhTrang.SelectedIndex = 0;
        }

        // Load danh sách phiếu mượn/trả (ĐÃ SỬA: Dùng Query hỗ trợ đa sách)
        private void LoadMuonTra(string filter = "", bool byMaDG = true)
        {
            // Query sử dụng STUFF/FOR XML PATH để tổng hợp danh sách sách mượn
            string sql =
                @"SELECT pm.MAPM,
                         pm.MADG,
                         dg.HOTEN AS TENDG,
                         pm.MANV,
                         nv.HOTEN AS TENNV,
                         pm.NGAYMUON,
                         pm.HANTRA,
                         pm.TONGSOLUONG, 
                         pt.NGAYTRA,
                         pt.TINHTRANG,
                         ISNULL(pt.MAPT, '') AS MAPT,
                         STUFF((SELECT ', ' + s.TENSACH + ' (' + CAST(ct.SOLUONGMUON AS NVARCHAR) + ')'
                                FROM CHITIET_PHIEUMUON ct JOIN SACH s ON ct.MASACH = s.MASACH
                                WHERE ct.MAPM = pm.MAPM FOR XML PATH('')), 1, 2, '') AS DANHSACHSACH
                  FROM PHIEUMUON pm
                  LEFT JOIN PHIEUTRA pt ON pm.MAPM = pt.MAPM
                  LEFT JOIN DOCGIA  dg ON pm.MADG = dg.MADG
                  LEFT JOIN NHANVIEN nv ON pm.MANV = nv.MANV";

            if (!string.IsNullOrWhiteSpace(filter))
            {
                if (byMaDG)
                    sql += " WHERE pm.MADG LIKE @Keyword";
                else
                    // Tìm kiếm theo Mã PM vì không còn MASACH trực tiếp trong PM
                    sql += " WHERE pm.MAPM LIKE @Keyword";
            }
            sql += " ORDER BY pm.NGAYMUON DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(filter))
                        cmd.Parameters.AddWithValue("@Keyword", "%" + filter + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvMuonTra.DataSource = dt;
                    lblTongSo.Text = "Tổng số phiếu: " + dt.Rows.Count;

                    // Cài đặt tiêu đề cột
                    if (dt.Columns.Contains("DANHSACHSACH"))
                    {
                        dgvMuonTra.Columns["DANHSACHSACH"].HeaderText = "Sách Mượn";
                        dgvMuonTra.Columns["DANHSACHSACH"].DisplayIndex = 4;
                    }
                    if (dt.Columns.Contains("TONGSOLUONG"))
                    {
                        dgvMuonTra.Columns["TONGSOLUONG"].HeaderText = "SL";
                        dgvMuonTra.Columns["TONGSOLUONG"].DisplayIndex = 5;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách mượn trả:\n" + ex.Message, "Lỗi");
            }
        }

        // ============ NÚT THÊM PHIẾU (TẠO MÃ TỰ ĐỘNG) ===============
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControls(true);

            // Tự động gán Mã Phiếu Mượn
            string nextMaPM = GetNextMaPM();
            if (string.IsNullOrEmpty(nextMaPM))
            {
                _isAdding = false;
                SetControls(false);
                return;
            }
            txtMaPM.Text = nextMaPM;

            // Focus vào nút chọn sách
            btnChonSach.Focus();
        }

        // ============ NÚT HỦY ===============
        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            ClearInputs();
            SetControls(false);
            LoadMuonTra(); // Tải lại để hiển thị dữ liệu gốc
        }

        // ============ NÚT LƯU (GỌI sp_MuonSach - ĐÃ SỬA CHO ĐA SÁCH) ===============
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!_isAdding)
                return;

            string maPM = txtMaPM.Text.Trim();
            string maDG = txtMaDG.Text.Trim();
            string maNV = txtMaNV.Text.Trim();

            // Kiểm tra danh sách sách đã chọn
            if (_selectedBooksDt == null || _selectedBooksDt.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sách để mượn.", "Lỗi nhập liệu");
                btnChonSach.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(maPM) ||
                string.IsNullOrWhiteSpace(maDG) ||
                string.IsNullOrWhiteSpace(maNV))
            {
                MessageBox.Show("Vui lòng điền đủ Mã ĐG (đã tự động điền) và Mã NV.", "Lỗi nhập liệu");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_MuonSach", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaPM", SqlDbType.Char, 5).Value = maPM;
                    cmd.Parameters.Add("@MaDG", SqlDbType.Char, 5).Value = maDG;
                    cmd.Parameters.Add("@MaNV", SqlDbType.Char, 5).Value = maNV;
                    cmd.Parameters.Add("@NgayMuon", SqlDbType.Date).Value = dtpNgayMuon.Value.Date;
                    cmd.Parameters.Add("@HanTra", SqlDbType.Date).Value = dtpHanTra.Value.Date;

                    // THAM SỐ MỚI: Truyền danh sách sách mượn dưới dạng Table-Valued Parameter
                    SqlParameter tvpParam = cmd.Parameters.Add("@ChiTietMuon", SqlDbType.Structured);
                    tvpParam.TypeName = "dbo.ChiTietMuonTableType"; // Tên kiểu bảng trong SQL
                    tvpParam.Value = _selectedBooksDt;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm phiếu mượn thành công.");
                _isAdding = false;
                SetControls(false);
                LoadMuonTra();
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi mượn sách: ";
                if (sqlex.Number == 547)
                {
                    errorMessage += "Mã Độc giả hoặc Mã NV không tồn tại.";
                }
                else if (sqlex.Number >= 50000)
                {
                    errorMessage = sqlex.Message; // Bắt lỗi RAISERROR từ SP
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

        // ============ SỰ KIỆN CHỌN SÁCH (ĐÃ SỬA: Cho phép thêm nhiều sách vào danh sách) ============
        private void btnChonSach_Click(object sender, EventArgs e)
        {
            if (!_isAdding)
                return;

            // HIỆN TẠI: TÔI SẼ SỬ DỤNG Frm_TimKiemTaiLieu để chọn TỪNG cuốn một
            using (Frm_TimKiemTaiLieu searchForm = new Frm_TimKiemTaiLieu())
            {
                if (searchForm.ShowDialog() == DialogResult.OK)
                {
                    string maSachMoi = searchForm.SelectedMaSach.Trim();
                    string tenSachMoi = searchForm.SelectedTenSach.Trim();
                    int soLuong = 1; // Giả sử mặc định mượn 1 cuốn

                    // Kiểm tra xem sách đã có trong danh sách mượn chưa
                    DataRow existingRow = _selectedBooksDt.AsEnumerable().FirstOrDefault(
                        row => row.Field<string>("MASACH") == maSachMoi
                    );

                    if (existingRow != null)
                    {
                        // Nếu đã có, ta chỉ cảnh báo và không thêm trùng
                        MessageBox.Show($"Sách '{tenSachMoi}' đã có trong danh sách mượn.", "Cảnh báo");
                    }
                    else
                    {
                        // Thêm sách mới vào danh sách
                        _selectedBooksDt.Rows.Add(maSachMoi, soLuong);

                        // Cập nhật hiển thị tổng quan
                        txtMaSach.Text = $"{_selectedBooksDt.Rows.Count} sách khác nhau đã được chọn.";

                        // Lần đầu tiên chọn sách, tự động điền Mã DG
                        if (_selectedBooksDt.Rows.Count == 1)
                        {
                            string autoMaDG = GetMaDGForNewLoan(maSachMoi);
                            if (!string.IsNullOrWhiteSpace(autoMaDG))
                            {
                                txtMaDG.Text = autoMaDG;
                                txtMaNV.Focus();
                            }
                            else
                            {
                                // Nếu không tìm được Mã Độc giả, xóa danh sách sách đã chọn và reset form
                                MessageBox.Show("Không thể tự động xác định Mã Độc giả. Vui lòng kiểm tra lại logic.", "Lỗi tự động điền");
                                ClearInputs();
                            }
                        }
                    }
                }
            }
        }

        // ============ NÚT TÌM (Giữ nguyên logic filter) ===============
        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTuKhoa.Text.Trim();
            bool byMaDG = rbTimTheoMaDG.Checked;
            LoadMuonTra(keyword, byMaDG);
        }

        // ============ CLICK LÊN DÒNG LƯỚI (ĐÃ SỬA) ===============
        private void dgvMuonTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvMuonTra.CurrentRow == null)
                return;

            DataGridViewRow row = dgvMuonTra.CurrentRow;

            // Xóa danh sách sách đã chọn cũ (chỉ dùng cho chế độ thêm mới)
            _selectedBooksDt.Clear();

            txtMaPM.Text = row.Cells["MAPM"].Value?.ToString();
            txtMaDG.Text = row.Cells["MADG"].Value?.ToString();
            txtMaNV.Text = row.Cells["MANV"].Value?.ToString();

            // HIỂN THỊ DANH SÁCH SÁCH TỔNG HỢP từ cột mới DANHSACHSACH
            txtMaSach.Text = row.Cells["DANHSACHSACH"].Value?.ToString();

            DateTime dt;
            if (DateTime.TryParse(row.Cells["NGAYMUON"].Value?.ToString(), out dt))
                dtpNgayMuon.Value = dt;
            if (DateTime.TryParse(row.Cells["HANTRA"].Value?.ToString(), out dt))
                dtpHanTra.Value = dt;

            // Xử lý NgayTra: nếu chưa trả thì không gán giá trị
            if (row.Cells["NGAYTRA"].Value != DBNull.Value && DateTime.TryParse(row.Cells["NGAYTRA"].Value?.ToString(), out dt))
                dtpNgayTra.Value = dt;
            else
                dtpNgayTra.Value = DateTime.Today; // Mặc định là hôm nay nếu chưa trả

            string tinhTrang = row.Cells["TINHTRANG"].Value?.ToString();
            if (!string.IsNullOrEmpty(tinhTrang))
                cboTinhTrang.Text = tinhTrang;
            else
                cboTinhTrang.SelectedIndex = 0;

            // Cập nhật trạng thái controls
            _isAdding = false;
            SetControls(false);

            bool daTra = !string.IsNullOrWhiteSpace(row.Cells["MAPT"].Value?.ToString());
            btnTraSach.Enabled = !daTra;
            btnHoanTac.Enabled = daTra;
        }


        // ============ NÚT TRẢ SÁCH (Giữ nguyên) ===============
        private void btnTraSach_Click(object sender, EventArgs e)
        {
            string maPM = txtMaPM.Text.Trim();
            string tinhTrang = cboTinhTrang.Text.Trim();

            if (string.IsNullOrEmpty(maPM))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần trả.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_TraSach", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Tham số cho Stored Procedure
                    cmd.Parameters.Add("@MaPM", SqlDbType.Char, 5).Value = maPM;
                    cmd.Parameters.Add("@NgayTra", SqlDbType.Date).Value = dtpNgayTra.Value.Date;
                    cmd.Parameters.Add("@TinhTrang", SqlDbType.NVarChar, 100).Value = tinhTrang;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Trả sách thành công. (Kiểm tra Phiếu Phạt nếu trễ/hỏng).");
                LoadMuonTra();
            }
            catch (SqlException sqlex)
            {
                string errorMessage = "Lỗi khi trả sách: ";
                if (sqlex.Number >= 50000)
                {
                    errorMessage = sqlex.Message; // Bắt lỗi RAISERROR từ SP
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

        // ============ NÚT HOÀN TÁC (Giữ nguyên) ===============
        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            string maPM = txtMaPM.Text.Trim();

            if (string.IsNullOrEmpty(maPM))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần hoàn tác.");
                return;
            }

            if (MessageBox.Show($"Hoàn tác trả sách cho phiếu {maPM}? Thao tác này sẽ xóa phiếu trả và phiếu phạt (nếu có).",
                                 "Xác nhận",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_HoanTacTraSach", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Tham số cho Stored Procedure
                    cmd.Parameters.Add("@MaPM", SqlDbType.Char, 5).Value = maPM;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Đã hoàn tác trả sách (phiếu trở lại trạng thái CHƯA TRẢ).");
                LoadMuonTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hoàn tác: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Giữ lại để Designer không báo lỗi event
        private void lblMaNV_Click(object sender, EventArgs e)
        {

        }
    }
}