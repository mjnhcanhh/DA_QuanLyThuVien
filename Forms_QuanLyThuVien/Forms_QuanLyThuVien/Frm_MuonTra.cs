using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_MuonTra : Form
    {
        // NHỚ sửa lại connection string cho đúng máy bạn nếu khác
        private readonly string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

        private bool _isAdding = false;   // đang ở chế độ thêm phiếu mượn

        public Frm_MuonTra()
        {
            InitializeComponent();
        }

        private void Frm_MuonTra_Load(object sender, EventArgs e)
        {
            // cấu hình lưới
            dgvMuonTra.AutoGenerateColumns = true;
            dgvMuonTra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMuonTra.ReadOnly = true;
            dgvMuonTra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuonTra.MultiSelect = false;

            // combo Tình trạng – giống dữ liệu PHIEUTRA bạn đã INSERT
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
            txtMaPM.Enabled = editing && _isAdding;
            txtMaDG.Enabled = editing;
            txtMaNV.Enabled = editing;
            txtMaSach.Enabled = editing;
            dtpNgayMuon.Enabled = editing;
            dtpHanTra.Enabled = editing;

            // Ngày trả & tình trạng chỉ dùng khi trả sách
            dtpNgayTra.Enabled = !editing;
            cboTinhTrang.Enabled = !editing;

            btnThem.Enabled = !editing;
            btnTraSach.Enabled = !editing;    // chỉ thao tác trên phiếu đã có
            btnHoanTac.Enabled = !editing;
            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;
        }

        private void ClearInputs()
        {
            txtMaPM.Clear();
            txtMaDG.Clear();
            txtMaNV.Clear();
            txtMaSach.Clear();

            dtpNgayMuon.Value = DateTime.Today;
            dtpHanTra.Value = DateTime.Today.AddDays(7);
            dtpNgayTra.Value = DateTime.Today;

            cboTinhTrang.SelectedIndex = 0;
        }

        // Load danh sách phiếu mượn/trả
        private void LoadMuonTra(string filter = "", bool byMaDG = true)
        {
            string sql =
                @"SELECT pm.MAPM,
                         pm.MADG,
                         dg.HOTEN  AS TENDG,
                         pm.MANV,
                         nv.HOTEN  AS TENNV,
                         pm.MASACH,
                         s.TENSACH,
                         pm.NGAYMUON,
                         pm.HANTRA,
                         pt.NGAYTRA,
                         pt.TINHTRANG
                  FROM PHIEUMUON pm
                  LEFT JOIN PHIEUTRA pt ON pm.MAPM = pt.MAPM
                  LEFT JOIN DOCGIA   dg ON pm.MADG = dg.MADG
                  LEFT JOIN NHANVIEN nv ON pm.MANV = nv.MANV
                  LEFT JOIN SACH     s  ON pm.MASACH = s.MASACH";

            if (!string.IsNullOrWhiteSpace(filter))
            {
                if (byMaDG)
                    sql += " WHERE pm.MADG LIKE @Keyword";
                else
                    sql += " WHERE pm.MASACH LIKE @Keyword";
            }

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
            }
        }

        // ============ NÚT THÊM PHIẾU ===============
        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControls(true);
            txtMaPM.Focus();
        }

        // ============ NÚT HỦY ===============
        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            ClearInputs();
            SetControls(false);
        }

        // ============ NÚT LƯU (GỌI sp_MuonSach) ===============
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!_isAdding)
                return;

            if (string.IsNullOrWhiteSpace(txtMaDG.Text) ||
                string.IsNullOrWhiteSpace(txtMaNV.Text) ||
                string.IsNullOrWhiteSpace(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã độc giả, Mã nhân viên, Mã sách.");
                return;
            }


            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_MuonSach", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // KHÔNG dùng @MaPM nữa, để SQL tự sinh
                    cmd.Parameters.AddWithValue("@MaDG", txtMaDG.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text.Trim());
                    cmd.Parameters.AddWithValue("@NgayMuon", dtpNgayMuon.Value.Date);
                    cmd.Parameters.AddWithValue("@HanTra", dtpHanTra.Value.Date);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }


                MessageBox.Show("Thêm phiếu mượn thành công.");
                _isAdding = false;
                SetControls(false);
                LoadMuonTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mượn sách: " + ex.Message);
            }
        }

        // ============ NÚT TÌM ===============
        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTuKhoa.Text.Trim();
            bool byMaDG = rbTimTheoMaDG.Checked;
            LoadMuonTra(keyword, byMaDG);
        }

        // ============ CLICK LÊN DÒNG LƯỚI ===============
        private void dgvMuonTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvMuonTra.CurrentRow == null)
                return;

            DataGridViewRow row = dgvMuonTra.CurrentRow;

            txtMaPM.Text = row.Cells["MAPM"].Value?.ToString();
            txtMaDG.Text = row.Cells["MADG"].Value?.ToString();
            txtMaNV.Text = row.Cells["MANV"].Value?.ToString();
            txtMaSach.Text = row.Cells["MASACH"].Value?.ToString();

            DateTime dt;
            if (DateTime.TryParse(row.Cells["NGAYMUON"].Value?.ToString(), out dt))
                dtpNgayMuon.Value = dt;
            if (DateTime.TryParse(row.Cells["HANTRA"].Value?.ToString(), out dt))
                dtpHanTra.Value = dt;
            if (DateTime.TryParse(row.Cells["NGAYTRA"].Value?.ToString(), out dt))
                dtpNgayTra.Value = dt;

            string tinhTrang = row.Cells["TINHTRANG"].Value?.ToString();
            if (!string.IsNullOrEmpty(tinhTrang))
                cboTinhTrang.Text = tinhTrang;
            else
                cboTinhTrang.SelectedIndex = 0;
        }

        private void lblMaNV_Click(object sender, EventArgs e)
        {
            // không làm gì, chỉ để Designer khỏi báo lỗi event
        }

        // ============ NÚT TRẢ SÁCH (GỌI sp_TraSach) ===============
        private void btnTraSach_Click(object sender, EventArgs e)
        {
            string maPM = txtMaPM.Text.Trim();
            string maSach = txtMaSach.Text.Trim();

            if (string.IsNullOrEmpty(maPM) || string.IsNullOrEmpty(maSach))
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
                    cmd.Parameters.AddWithValue("@MaPM", maPM);
                    cmd.Parameters.AddWithValue("@MaSach", maSach);
                    cmd.Parameters.AddWithValue("@NgayTra", dtpNgayTra.Value.Date);
                    cmd.Parameters.AddWithValue("@TinhTrang", cboTinhTrang.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Trả sách thành công.");
                LoadMuonTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi trả sách: " + ex.Message);
            }
        }

        // ============ NÚT HOÀN TÁC (GỌI sp_HoanTacTraSach) ===============
        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            string maPM = txtMaPM.Text.Trim();
            string maSach = txtMaSach.Text.Trim();

            if (string.IsNullOrEmpty(maPM) || string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần hoàn tác.");
                return;
            }

            if (MessageBox.Show($"Hoàn tác trả sách cho phiếu {maPM}?",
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
                    cmd.Parameters.AddWithValue("@MaPM", maPM);
                    cmd.Parameters.AddWithValue("@MaSach", maSach);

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
    }
}
