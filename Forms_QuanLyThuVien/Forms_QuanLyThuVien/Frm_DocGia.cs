using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_DocGia : Form
    {
        // Connection QL_THUVIEN của bạn
        private readonly string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

        private bool _isAdding = false;   // true = thêm, false = sửa

        public Frm_DocGia()
        {
            // Phóng to font cho toàn form
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            InitializeComponent();
        }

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
            txtMaDG.Enabled = editing && _isAdding;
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

        // ====== LOAD ĐỘC GIẢ TỪ DB (gọi PROCEDURE) ======
        private void LoadDocGia()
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
            txtMaDG.Focus();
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
            txtMaDG.Enabled = false;  // không cho sửa mã
        }

        // ====== NÚT LƯU (THÊM / SỬA) ======
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Mã độc giả và Họ tên không được để trống!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = _isAdding ? "sp_DocGia_Insert" : "sp_DocGia_Update";

                    cmd.Parameters.AddWithValue("@MaDG", txtMaDG.Text.Trim());
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@Phai", cboGioiTinh.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                LoadDocGia();
                _isAdding = false;
                SetControls(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu độc giả: " + ex.Message, "Lỗi");
            }
        }

        // ====== NÚT XÓA ======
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
                    cmd.Parameters.AddWithValue("@MaDG", txtMaDG.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa độc giả thành công!", "Thông báo");
                LoadDocGia();
                lblTongTienDG.Text = "0 đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa độc giả: " + ex.Message, "Lỗi");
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

            cboGioiTinh.SelectedItem = row.Cells["PHAI"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DIACHI"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();
            txtEmail.Text = row.Cells["EMAIL"].Value?.ToString();

            _isAdding = false;
            SetControls(false);
        }

        // ====== FUNCTION: GỌI fn_TongTienTheoDocGia ======
        private decimal GetTongTienTheoDocGia(string maDG)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT dbo.fn_TongTienTheoDocGia(@MADG)", conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@MADG", maDG);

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
