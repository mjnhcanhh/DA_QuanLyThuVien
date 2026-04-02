using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_PhieuPhat : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        private SqlDataAdapter _daPhieuPhat;
        private DataTable _dtPhieuPhat;

        public Frm_PhieuPhat()
        {
            InitializeComponent();
        }

        private void Frm_PhieuPhat_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu khi form load
            LoadData();
        }

        // Phương thức: Tải dữ liệu từ CSDL
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    // Dùng SP đã bổ sung: sp_PhieuPhat_SelectAll
                    _daPhieuPhat = new SqlDataAdapter("sp_PhieuPhat_SelectAll", conn);
                    _daPhieuPhat.SelectCommand.CommandType = CommandType.StoredProcedure;

                    _dtPhieuPhat = new DataTable();
                    _daPhieuPhat.Fill(_dtPhieuPhat);
                    dgvPhieuPhat.DataSource = _dtPhieuPhat;

                    // Đặt tên cột
                    dgvPhieuPhat.Columns["MAPP"].HeaderText = "Mã PP";
                    dgvPhieuPhat.Columns["MAPT"].HeaderText = "Mã PT";
                    dgvPhieuPhat.Columns["MAPM"].HeaderText = "Mã PM";
                    dgvPhieuPhat.Columns["NGAYTRA"].HeaderText = "Ngày Trả";
                    dgvPhieuPhat.Columns["LYDO"].HeaderText = "Lý Do Phạt";
                    dgvPhieuPhat.Columns["TIENPHAT"].HeaderText = "Tiền Phạt";

                    // Định dạng cột tiền
                    dgvPhieuPhat.Columns["TIENPHAT"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Phiếu Phạt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: Xóa trắng Controls
        private void ClearControls()
        {
            txtMaPP.Text = "";
            txtMaPT.Text = "";
            txtMaPM.Text = "";
            txtNgayTra.Text = "";
            txtLyDo.Text = "";
            txtTienPhat.Text = "";
        }

        // ------------------ SỰ KIỆN NÚT ------------------
        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearControls();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuPhat.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn Phiếu Phạt cần xóa.", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa Phiếu Phạt này không? Thao tác này có thể làm mất dữ liệu lịch sử.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            string maPP = dgvPhieuPhat.SelectedRows[0].Cells["MAPP"].Value.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_PhieuPhat_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPP", maPP);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Xóa Phiếu Phạt thành công!", "Thông báo");
                    LoadData();
                    ClearControls();
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Lỗi CSDL khi xóa: " + sqlEx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa Phiếu Phạt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------ SỰ KIỆN DATAGRIDVIEW ------------------
        private void dgvPhieuPhat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuPhat.Rows[e.RowIndex];

                txtMaPP.Text = row.Cells["MAPP"].Value.ToString().Trim();
                txtMaPT.Text = row.Cells["MAPT"].Value.ToString().Trim();
                txtMaPM.Text = row.Cells["MAPM"].Value.ToString().Trim();
                txtNgayTra.Text = row.Cells["NGAYTRA"].Value.ToString().Split(' ')[0]; // Lấy phần ngày
                txtLyDo.Text = row.Cells["LYDO"].Value.ToString().Trim();

                // Hiển thị tiền tệ
                decimal tienPhat = Convert.ToDecimal(row.Cells["TIENPHAT"].Value);
                txtTienPhat.Text = tienPhat.ToString("N0") + " VND";
            }
        }
    }
}