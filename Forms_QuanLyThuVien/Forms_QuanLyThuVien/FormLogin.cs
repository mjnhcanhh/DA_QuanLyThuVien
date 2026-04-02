using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration; 

namespace Forms_QuanLyThuVien
{
    public partial class FormLogin : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString; 
        public FormLogin()
        {
            InitializeComponent();
            btnDangNhap.Text = "Đăng nhập";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                // sp_NhanVien_Login đã được thiết lập đúng để sử dụng Stored Procedure
                using (SqlCommand cmd = new SqlCommand("sp_NhanVien_Login", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TaiKhoan", txtTaiKhoan.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string hoTen = reader["HoTen"].ToString();
                        string tk = reader["TaiKhoan"].ToString();
                        string role = reader["Role"].ToString(); 
                        reader.Close();

                        // Mở form chính, dùng constructor mặc định
                        FormMain main = new FormMain();
                        // CẬP NHẬT: Truyền thông tin Tên, Tài khoản VÀ Vai trò
                        main.SetThongTinNhanVien(hoTen, tk, role);

                        this.Hide();         
                        main.Show();
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Đăng nhập thất bại");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick();
            }
        }
    }
}