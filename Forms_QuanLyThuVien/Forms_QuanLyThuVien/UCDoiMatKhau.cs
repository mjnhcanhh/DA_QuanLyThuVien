using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class UCDoiMatKhau : UserControl
    {
        private string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

        public UCDoiMatKhau()
        {
            InitializeComponent();
            this.BackColor = System.Drawing.Color.White;
        }

        private void btnDoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhauCu.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhauMoi.Text) ||
                string.IsNullOrWhiteSpace(txtNhapLai.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            if (txtMatKhauMoi.Text != txtNhapLai.Text)
            {
                MessageBox.Show("Mật khẩu mới và nhập lại không khớp!", "Thông báo");
                return;
            }

            try
            {
                int rows;

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE NhanVien
                      SET MatKhau = @MatKhauMoi
                      WHERE TaiKhoan = @TaiKhoan AND MatKhau = @MatKhauCu", conn))
                {
                    cmd.Parameters.AddWithValue("@TaiKhoan", txtTaiKhoan.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhauCu", txtMatKhauCu.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhauMoi", txtMatKhauMoi.Text.Trim());

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                if (rows == 0)
                {
                    MessageBox.Show(
                        "Tài khoản hoặc mật khẩu cũ không đúng!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xoá nội dung ô nhập
                txtMatKhauCu.Clear();
                txtMatKhauMoi.Clear();
                txtNhapLai.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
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
