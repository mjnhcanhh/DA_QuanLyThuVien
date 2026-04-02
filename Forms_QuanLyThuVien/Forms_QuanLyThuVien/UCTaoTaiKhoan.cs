using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration; 

namespace Forms_QuanLyThuVien
{
    public partial class UCTaoTaiKhoan : UserControl
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        public UCTaoTaiKhoan()
        {
            InitializeComponent();
            this.BackColor = System.Drawing.Color.White;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ các controls (txtMaNV đã tồn tại)
            string maNV = txtMaNV.Text.Trim();
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string nhapLai = txtNhapLai.Text.Trim();
            // txtHoTen không cần thiết vì SP chỉ cập nhật TK/MK cho MaNV đã có.

            // 1. Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(maNV) ||
                string.IsNullOrWhiteSpace(taiKhoan) ||
                string.IsNullOrWhiteSpace(matKhau) ||
                string.IsNullOrWhiteSpace(nhapLai))
            {
                MessageBox.Show("Vui lòng nhập Mã NV, Tài khoản và Mật khẩu!", "Thông báo");
                return;
            }

            if (matKhau != nhapLai)
            {
                MessageBox.Show("Mật khẩu và nhập lại không khớp!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                // Dùng Stored Procedure sp_NhanVien_Create
                using (SqlCommand cmd = new SqlCommand("sp_NhanVien_Create", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // === SỬ DỤNG ADD() RÕ RÀNG VỚI KIỂU DỮ LIỆU CHÍNH XÁC ===
                    // MaNV là CHAR(5)
                    cmd.Parameters.Add("@MaNV", SqlDbType.Char, 5).Value = maNV;

                    // TaiKhoan là NVARCHAR(50)
                    cmd.Parameters.Add("@TaiKhoan", SqlDbType.NVarChar, 50).Value = taiKhoan;

                    // MatKhau là NVARCHAR(50)
                    cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 50).Value = matKhau;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Tạo/Cập nhật tài khoản thành công!", "Thông báo");

                // Xoá nội dung ô nhập sau khi thành công
                txtMaNV.Clear();
                txtTaiKhoan.Clear();
                txtMatKhau.Clear();
                txtNhapLai.Clear();
            }
            catch (SqlException sqlex)
            {
                // Bắt lỗi RAISERROR từ Stored Procedure (ví dụ: Mã NV không tồn tại, TK đã tồn tại)
                if (sqlex.Number >= 50000)
                {
                    MessageBox.Show(sqlex.Message, "Tạo tài khoản thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                // Bắt lỗi do độ dài hoặc kiểu dữ liệu không khớp
                else if (sqlex.Number == 8152)
                {
                    MessageBox.Show("Lỗi: Dữ liệu quá dài so với quy định. Mã NV phải là CHAR(5).",
                        "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + sqlex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // tắt cái khung tạo tài khoản
            if (this.Parent != null)
            {
                this.Parent.Controls.Remove(this);
            }
        }
    }
}