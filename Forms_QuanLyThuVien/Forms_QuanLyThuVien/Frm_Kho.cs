using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_Kho : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private SqlDataAdapter _daKho;
        private DataTable _dtKho;

        // Trạng thái thao tác: 1=Thêm, 2=Sửa, 0=Xem
        private int _state = 0;

        public Frm_Kho()
        {
            InitializeComponent();
        }

        // ============ HÀM LẤY MÃ KHO TỰ ĐỘNG ============
        private string GetNextMaKho()
        {
            string nextMaKho = "K01";
            string sql = "SELECT MAX(MAKHO) FROM KHO";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxMaKho = result.ToString().Trim();
                        // Đảm bảo mã có prefix "K" và đủ dài để phân tích
                        if (maxMaKho.StartsWith("K", StringComparison.OrdinalIgnoreCase) && maxMaKho.Length > 1)
                        {
                            string numberPart = maxMaKho.Substring(1);
                            if (int.TryParse(numberPart, out int number))
                            {
                                number++;
                                nextMaKho = "K" + number.ToString("D2");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã Kho tự động: " + ex.Message, "Lỗi");
                return "";
            }
            return nextMaKho;
        }
        // ===============================================

        private void Frm_Kho_Load(object sender, EventArgs e)
        {
            LoadData();
            SetControls(true);
        }

        // Phương thức: Tải dữ liệu từ CSDL
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    _daKho = new SqlDataAdapter("sp_Kho_SelectAll", conn);
                    _dtKho = new DataTable();
                    _daKho.Fill(_dtKho);
                    dgvKho.DataSource = _dtKho;

                    // Đặt tên cột
                    dgvKho.Columns["MAKHO"].HeaderText = "Mã Kho";
                    dgvKho.Columns["TENKHO"].HeaderText = "Tên Kho";
                    dgvKho.Columns["VITRI"].HeaderText = "Vị trí";
                    dgvKho.Columns["SUCCHUA"].HeaderText = "Sức chứa";

                    // Định dạng cột Sức chứa
                    dgvKho.Columns["SUCCHUA"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: Thiết lập trạng thái các nút và controls
        private void SetControls(bool isView)
        {
            // Trạng thái Xem (View)
            btnThem.Enabled = isView;
            btnSua.Enabled = isView;
            btnXoa.Enabled = isView;
            dgvKho.Enabled = isView;

            // Trạng thái Thêm/Sửa (Edit/Add)
            btnLuu.Enabled = !isView;
            btnHuy.Enabled = !isView;

            // Controls nhập liệu
            // Mã Kho luôn là ReadOnly
            txtMaKho.ReadOnly = true;

            // Các trường khác chỉ ReadOnly khi ở trạng thái View
            txtTenKho.ReadOnly = isView;
            txtViTri.ReadOnly = isView;
            txtSucChua.ReadOnly = isView;
        }

        // Phương thức: Xóa trắng Controls
        private void ClearControls()
        {
            txtMaKho.Text = "";
            txtTenKho.Text = "";
            txtViTri.Text = "";
            txtSucChua.Value = 0;
        }

        // ------------------ SỰ KIỆN NÚT ------------------

        private void btnThem_Click(object sender, EventArgs e)
        {
            _state = 1; // Trạng thái Thêm
            ClearControls();
            SetControls(false);

            // Tự động tạo Mã Kho
            string nextMaKho = GetNextMaKho();
            if (string.IsNullOrEmpty(nextMaKho))
            {
                SetControls(true); // Nếu lỗi, quay lại trạng thái xem
                _state = 0;
                return;
            }
            txtMaKho.Text = nextMaKho; // Gán mã tự động

            txtTenKho.Focus(); // Chuyển focus sang Tên Kho
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn Kho cần sửa.", "Thông báo");
                return;
            }
            _state = 2; // Trạng thái Sửa
            SetControls(false);
            // txtMaKho.ReadOnly = true; đã được xử lý trong SetControls
            txtTenKho.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn Kho cần xóa.", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa Kho này không? (Lưu ý: Không thể xóa nếu còn sách tham chiếu)", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            string maKho = dgvKho.SelectedRows[0].Cells["MAKHO"].Value.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Kho_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaKho", maKho);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Xóa Kho thành công!", "Thông báo");
                    LoadData();
                }
            }
            catch (SqlException sqlEx)
            {
                // Xử lý lỗi FK Constraint (Không thể xóa nếu có sách)
                if (sqlEx.Number == 547)
                {
                    MessageBox.Show("Không thể xóa Kho này vì đã có sách thuộc Kho này. Vui lòng cập nhật sách trước.", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi CSDL khi xóa: " + sqlEx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa Kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKho.Text) || string.IsNullOrWhiteSpace(txtTenKho.Text))
            {
                MessageBox.Show("Mã Kho và Tên Kho không được để trống.", "Cảnh báo");
                return;
            }

            string spName = (_state == 1) ? "sp_Kho_Insert" : "sp_Kho_Update";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Sử dụng SqlDbType.Char cho Mã Kho để tránh lỗi khoảng trắng
                    cmd.Parameters.Add("@MaKho", SqlDbType.Char, 5).Value = txtMaKho.Text.Trim();

                    // Sử dụng SqlDbType.NVarChar cho Tên Kho và Vị Trí
                    cmd.Parameters.Add("@TenKho", SqlDbType.NVarChar, 100).Value = txtTenKho.Text.Trim();

                    object viTriValue = string.IsNullOrWhiteSpace(txtViTri.Text) ? (object)DBNull.Value : txtViTri.Text.Trim();
                    cmd.Parameters.Add("@ViTri", SqlDbType.NVarChar, 255).Value = viTriValue;

                    // Sức chứa là INT
                    cmd.Parameters.AddWithValue("@SucChua", (int)txtSucChua.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show((_state == 1) ? "Thêm Kho thành công!" : "Cập nhật Kho thành công!", "Thông báo");
                    _state = 0;
                    LoadData();
                    SetControls(true);
                    ClearControls();
                }
            }
            catch (SqlException sqlEx)
            {
                string errorMessage = "Lỗi CSDL: ";
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Lỗi PK/Unique
                {
                    errorMessage += "Mã Kho đã tồn tại hoặc Tên Kho bị trùng lặp.";
                }
                else if (sqlEx.Number == 8152) // Lỗi Truncation
                {
                    errorMessage += "Dữ liệu quá dài so với quy định (Mã Kho 5 ký tự).";
                }
                else
                {
                    errorMessage += sqlEx.Message;
                }
                MessageBox.Show(errorMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thao tác: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            _state = 0;
            SetControls(true);
            ClearControls();
        }

        // ------------------ SỰ KIỆN DATAGRIDVIEW ------------------
        private void dgvKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKho.Rows[e.RowIndex];
                txtMaKho.Text = row.Cells["MAKHO"].Value.ToString().Trim();
                txtTenKho.Text = row.Cells["TENKHO"].Value.ToString().Trim();
                txtViTri.Text = row.Cells["VITRI"].Value.ToString().Trim();

                // Kiểm tra và gán giá trị cho NumericUpDown
                if (row.Cells["SUCCHUA"].Value != DBNull.Value)
                {
                    txtSucChua.Value = Convert.ToInt32(row.Cells["SUCCHUA"].Value);
                }
                else
                {
                    txtSucChua.Value = 0;
                }
            }
        }
    }
}