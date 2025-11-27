using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_NhanVien : Form
    {
        // CHỈNH LẠI CHO ĐÚNG TÊN SERVER CỦA BẠN
        private readonly string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

        private bool _isAdding = false;   // true = Thêm, false = Sửa

        public Frm_NhanVien()
        {
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        // ====== LOAD FORM ======
        private void Frm_NhanVien_Load(object sender, EventArgs e)
        {
            // combobox giới tính
            cboPhaiNV.Items.Clear();
            cboPhaiNV.Items.Add("Nam");
            cboPhaiNV.Items.Add("Nữ");
            cboPhaiNV.SelectedIndex = 0;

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
            txtMaNV.Enabled = editing && _isAdding;
            txtHoTenNV.Enabled = editing;
            cboPhaiNV.Enabled = editing;
            txtChucVuNV.Enabled = editing;
            dtNgayVaoNV.Enabled = editing;
            txtLuongNV.Enabled = editing;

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
            txtChucVuNV.Clear();
            txtLuongNV.Clear();
            if (cboPhaiNV.Items.Count > 0)
                cboPhaiNV.SelectedIndex = 0;
            dtNgayVaoNV.Value = DateTime.Today;
        }

        // ====== LOAD NHÂN VIÊN ======
        private void LoadNhanVien()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG FROM NHANVIEN ORDER BY MANV", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvNhanVien.DataSource = dt;
                lblTongSoNV.Text = "Tổng số nhân viên: " + dt.Rows.Count;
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
            txtChucVuNV.Text = row.Cells["CHUCVU"].Value?.ToString();

            if (DateTime.TryParse(row.Cells["NGAYVAOLAM"].Value?.ToString(), out DateTime ngayVao))
                dtNgayVaoNV.Value = ngayVao;

            txtLuongNV.Text = row.Cells["LUONG"].Value?.ToString();

            _isAdding = false;
            SetControlsNV(false);
        }

        // ====== NÚT THÊM ======
        private void btnThemNV_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControlsNV(true);
            txtMaNV.Focus();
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
            txtMaNV.Enabled = false; // không cho sửa mã
        }

        // ====== NÚT LƯU (THÊM / SỬA) ======
        private void btnLuuNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTenNV.Text) ||
                string.IsNullOrWhiteSpace(txtChucVuNV.Text) ||
                string.IsNullOrWhiteSpace(txtLuongNV.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo");
                return;
            }

            if (!decimal.TryParse(txtLuongNV.Text, out decimal luong))
            {
                MessageBox.Show("Lương phải là số.", "Thông báo");
                txtLuongNV.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                if (_isAdding)
                {
                    cmd.CommandText = @"
                        INSERT INTO NHANVIEN(MANV, HOTEN, PHAI, CHUCVU, NGAYVAOLAM, LUONG)
                        VALUES(@MANV, @HOTEN, @PHAI, @CHUCVU, @NGAYVAOLAM, @LUONG)";
                }
                else
                {
                    cmd.CommandText = @"
                        UPDATE NHANVIEN
                        SET HOTEN = @HOTEN,
                            PHAI = @PHAI,
                            CHUCVU = @CHUCVU,
                            NGAYVAOLAM = @NGAYVAOLAM,
                            LUONG = @LUONG
                        WHERE MANV = @MANV";
                }

                cmd.Parameters.AddWithValue("@MANV", txtMaNV.Text.Trim());
                cmd.Parameters.AddWithValue("@HOTEN", txtHoTenNV.Text.Trim());
                cmd.Parameters.AddWithValue("@PHAI", cboPhaiNV.Text);
                cmd.Parameters.AddWithValue("@CHUCVU", txtChucVuNV.Text.Trim());
                cmd.Parameters.AddWithValue("@NGAYVAOLAM", dtNgayVaoNV.Value.Date);
                cmd.Parameters.AddWithValue("@LUONG", luong);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                    LoadNhanVien();
                    SetControlsNV(false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu nhân viên: " + ex.Message, "Lỗi");
                }
            }
        }

        // ====== NÚT XÓA ======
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
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM NHANVIEN WHERE MANV = @MANV", conn))
            {
                cmd.Parameters.AddWithValue("@MANV", txtMaNV.Text.Trim());

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa nhân viên!", "Thông báo");
                    LoadNhanVien();
                    ClearInputs();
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
