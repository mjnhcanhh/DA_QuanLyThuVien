using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TaiLieu : Form
    {
        private readonly string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

        private bool _isAdding = false;

        public Frm_TaiLieu()
        {
            // phóng to chữ nhẹ
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

        private void Frm_TaiLieu_Load(object sender, EventArgs e)
        {
            // màu nền giống form khác
            this.BackColor = Color.GhostWhite;
            dgvTaiLieu.BackgroundColor = Color.White;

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
            txtMaSach.Enabled = editing && _isAdding;
            txtTenSach.Enabled = editing;
            txtNamXB.Enabled = editing;
            txtGia.Enabled = editing;
            txtSoLuong.Enabled = editing;
            txtMaTL.Enabled = editing;
            txtMaTG.Enabled = editing;
            txtMaNXB.Enabled = editing;
            txtMaKho.Enabled = editing;

            btnLuu.Enabled = editing;
            btnHuy.Enabled = editing;

            btnThem.Enabled = !editing;
            btnSua.Enabled = !editing && dgvTaiLieu.Rows.Count > 0;
            btnXoa.Enabled = !editing && dgvTaiLieu.Rows.Count > 0;
            btnThoat.Enabled = !editing;
        }

        // Load dữ liệu từ proc
        private void LoadTaiLieu()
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

            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            txtGia.Clear();
            txtSoLuong.Clear();
            txtMaTL.Clear();
            txtMaTG.Clear();
            txtMaNXB.Clear();
            txtMaKho.Clear();

            SetControls(true);
            txtMaSach.Focus();
        }

        // click grid -> đổ dữ liệu
        private void dgvTaiLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTaiLieu.CurrentRow == null)
                return;

            txtMaSach.Text = dgvTaiLieu.CurrentRow.Cells["MASACH"].Value.ToString();
            txtTenSach.Text = dgvTaiLieu.CurrentRow.Cells["TENSACH"].Value.ToString();
            txtNamXB.Text = dgvTaiLieu.CurrentRow.Cells["NAMXB"].Value.ToString();
            txtGia.Text = dgvTaiLieu.CurrentRow.Cells["GIA"].Value.ToString();
            txtSoLuong.Text = dgvTaiLieu.CurrentRow.Cells["SOLUONG"].Value.ToString();
            txtMaTL.Text = dgvTaiLieu.CurrentRow.Cells["MATL"].Value.ToString();
            txtMaTG.Text = dgvTaiLieu.CurrentRow.Cells["MATG"].Value.ToString();
            txtMaNXB.Text = dgvTaiLieu.CurrentRow.Cells["MANXB"].Value.ToString();
            txtMaKho.Text = dgvTaiLieu.CurrentRow.Cells["MAKHO"].Value.ToString();

            _isAdding = false;
            SetControls(false);
        }

        // ===== NÚT LƯU =====
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
                string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Mã tài liệu và Tên tài liệu không được để trống!",
                                "Thông báo");
                return;
            }

            // parse số
            int nam;
            int soLuong;
            decimal gia;

            if (!int.TryParse(txtNamXB.Text.Trim(), out nam))
            {
                MessageBox.Show("Năm xuất bản phải là số!", "Thông báo");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out soLuong))
            {
                MessageBox.Show("Số lượng phải là số!", "Thông báo");
                return;
            }

            if (!decimal.TryParse(txtGia.Text.Trim(), out gia))
            {
                MessageBox.Show("Giá phải là số!", "Thông báo");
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

                    cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text.Trim());
                    cmd.Parameters.AddWithValue("@NamXB", nam);
                    cmd.Parameters.AddWithValue("@Gia", gia);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmd.Parameters.AddWithValue("@MaTL", txtMaTL.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaTG", txtMaTG.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNXB", txtMaNXB.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaKho", txtMaKho.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                LoadTaiLieu();
                _isAdding = false;
                SetControls(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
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

        // ===== NÚT XÓA =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiLieu.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tài liệu cần xóa!", "Thông báo");
                return;
            }

            string maSach = dgvTaiLieu.CurrentRow.Cells["MASACH"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa sách {maSach}?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM SACH WHERE MASACH = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maSach);

                try
                {
                    conn.Open();

                    int n = cmd.ExecuteNonQuery();

                    if (n > 0)
                    {
                        MessageBox.Show("Đã xóa sách thành công!", "Thông báo");
                    }
                }
                catch (SqlException ex)
                {
                    // BẮT LỖI DO TRIGGER RAISERROR BẮN RA
                    MessageBox.Show(ex.Message,
                                    "Không thể xóa sách",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
                finally
                {
                    LoadTaiLieu(); // load lại lưới sau khi xóa
                }
            }
        }


        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            SetControls(false);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
