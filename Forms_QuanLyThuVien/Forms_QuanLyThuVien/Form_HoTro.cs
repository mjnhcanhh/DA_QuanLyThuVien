using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Forms_QuanLyThuVien
{
    public partial class Form_HoTro : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        public Form_HoTro()
        {
            InitializeComponent();

        }

        /// <summary>
        /// Phương thức xử lý sự kiện khi nút "Gửi" được nhấn
        /// </summary>
        private void btnGui_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu bắt buộc (Nội dung)
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Vui lòng nhập nội dung yêu cầu hỗ trợ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string noiDung = txtNoiDung.Text.Trim();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("sp_ThemPhanHoi", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Thêm tham số
                        // Sử dụng DBNull.Value cho các trường không bắt buộc (HoTen, Email)
                        command.Parameters.AddWithValue("@HoTen", string.IsNullOrEmpty(hoTen) ? (object)DBNull.Value : hoTen);
                        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                        command.Parameters.AddWithValue("@NoiDung", noiDung);

                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }

                MessageBox.Show("Yêu cầu hỗ trợ của bạn đã được gửi thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa nội dung đã nhập sau khi gửi
                txtHoTen.Clear();
                txtEmail.Clear();
                txtNoiDung.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi yêu cầu hỗ trợ: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Phương thức xử lý sự kiện khi nút "Thoát" được nhấn
        /// </summary>
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}