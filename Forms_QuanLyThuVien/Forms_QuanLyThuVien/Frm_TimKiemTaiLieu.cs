using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TimKiemTaiLieu : Form
    {
        // Chuỗi kết nối giống các form khác
        private readonly string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

        public Frm_TimKiemTaiLieu()
        {
            InitializeComponent();
        }

        private void Frm_TimKiemTaiLieu_Load(object sender, EventArgs e)
        {
            // Mặc định tìm theo mã
            rdoMaSach.Checked = true;

            // Format grid
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTuKhoa.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa cần tìm!", "Thông báo");
                txtTuKhoa.Focus();
                return;
            }

            // Xác định proc & tham số
            string procName;
            string paramName;

            if (rdoMaSach.Checked)
            {
                procName = "sp_Sach_TimTheoMa";
                paramName = "@Ma";
            }
            else if (rdoTenSach.Checked)
            {
                procName = "sp_Sach_TimTheoTen";
                paramName = "@Ten";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn kiểu tìm kiếm!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue(paramName, keyword);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKetQua.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Không tìm thấy tài liệu nào phù hợp!", "Kết quả");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
