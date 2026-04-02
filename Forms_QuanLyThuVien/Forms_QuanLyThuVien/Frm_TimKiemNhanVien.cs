using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TimKiemNhanVien : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        public Frm_TimKiemNhanVien()
        {
            InitializeComponent();
        }

        private void Frm_TimKiemNhanVien_Load(object sender, EventArgs e)
        {
            rdoMaNV.Checked = true;  // mặc định tìm theo mã
            LoadAllNhanVien();
        }

        private void LoadAllNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_NhanVien_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvNhanVien.DataSource = dt;
                    FormatGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvNhanVien.Columns.Count == 0) return;

            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvNhanVien.Columns["MANV"].HeaderText = "Mã nhân viên";
            dgvNhanVien.Columns["HOTEN"].HeaderText = "Họ tên";
            dgvNhanVien.Columns["PHAI"].HeaderText = "Giới tính";
            dgvNhanVien.Columns["CHUCVU"].HeaderText = "Chức vụ";
            dgvNhanVien.Columns["NGAYVAOLAM"].HeaderText = "Ngày vào làm";
            dgvNhanVien.Columns["LUONG"].HeaderText = "Lương";

            dgvNhanVien.Columns["NGAYVAOLAM"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvNhanVien.Columns["LUONG"].DefaultCellStyle.Format = "N0";
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTuKhoa.Text.Trim();
            int option = rdoMaNV.Checked ? 1 : 2; // 1 = mã, 2 = tên

            // Nếu không nhập gì -> load hết
            if (string.IsNullOrEmpty(keyword))
            {
                LoadAllNhanVien();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_NhanVien_TimKiem", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Sử dụng ADD() rõ ràng để đảm bảo kiểu dữ liệu (Option là INT)
                    cmd.Parameters.Add("@Option", SqlDbType.Int).Value = option;

                    // Sử dụng ADD() rõ ràng cho Keyword (NVARCHAR) để hỗ trợ tiếng Việt và tránh lỗi type
                    // Đã loại bỏ .Trim() ở đây vì đã trim ở biến keyword và đảm bảo tham số NVARCHAR(100)
                    cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = keyword;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvNhanVien.DataSource = dt;
                    FormatGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm nhân viên:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Đóng child form (FormMain sẽ hiển thị lại màn hình chính)
            this.Close();
        }
    }
}