using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration; 
namespace Forms_QuanLyThuVien
{
    public partial class UCDoiMatKhau : UserControl
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        public UCDoiMatKhau()
        {
            InitializeComponent();
            this.BackColor = System.Drawing.Color.White;
        }

        private void btnDoi_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhauCu = txtMatKhauCu.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text.Trim();
            string nhapLai = txtNhapLai.Text.Trim();

            // 1. Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(taiKhoan) ||
                string.IsNullOrWhiteSpace(matKhauCu) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(nhapLai))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            if (matKhauMoi != nhapLai)
            {
                MessageBox.Show("Mật khẩu mới và nhập lại không khớp!", "Thông báo");
                return;
            }

            // Đảm bảo mật khẩu mới khác mật khẩu cũ (Logic nghiệp vụ)
            if (matKhauMoi == matKhauCu)
            {
                MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                // Dùng Stored Procedure đã định nghĩa trong SQL Canvas
                using (SqlCommand cmd = new SqlCommand("sp_NhanVien_ChangePassword", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Tham số cho Stored Procedure
                    cmd.Parameters.Add("@TaiKhoan", SqlDbType.NVarChar, 50).Value = taiKhoan;
                    cmd.Parameters.Add("@MatKhauCu", SqlDbType.NVarChar, 50).Value = matKhauCu;
                    cmd.Parameters.Add("@MatKhauMoi", SqlDbType.NVarChar, 50).Value = matKhauMoi;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    // Stored Procedure trong SQL Canvas sử dụng RAISERROR khi sai TK/MK cũ.
                    // Nếu không có lỗi SQL và lệnh thực thi thành công:
                    if (rows > 0)
                    {
                        MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Xoá nội dung ô nhập
                        txtMatKhauCu.Clear();
                        txtMatKhauMoi.Clear();
                        txtNhapLai.Clear();
                        return;
                    }
                    else if (rows == 0)
                    {
                        // Trường hợp SP không dùng RAISERROR mà chỉ không UPDATE (rows = 0)
                        MessageBox.Show("Tài khoản hoặc mật khẩu cũ không đúng!", "Thông báo",
                             MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch (SqlException sqlex)
            {
                // Bắt lỗi RAISERROR (Level 16) từ Stored Procedure
                if (sqlex.Number >= 50000)
                {
                    MessageBox.Show(sqlex.Message, "Đổi mật khẩu thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + sqlex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // đóng khung đổi mật khẩu
            if (this.Parent != null)
                this.Parent.Controls.Remove(this);
        }
    }
}