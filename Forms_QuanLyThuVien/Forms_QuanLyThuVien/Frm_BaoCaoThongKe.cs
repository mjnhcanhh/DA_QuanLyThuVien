using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Configuration; 

namespace Forms_QuanLyThuVien
{
    public partial class Frm_BaoCaoThongKe : Form
    {
        private readonly string _connectionString =
             ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        public Frm_BaoCaoThongKe()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        }

        private void Frm_BaoCaoThongKe_Load(object sender, EventArgs e)
        {
            // màu mè nhẹ
            this.BackColor = Color.GhostWhite;
            dgvBaoCao.BackgroundColor = Color.White;
            dgvBaoCao.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvBaoCao.DefaultCellStyle.SelectionForeColor = Color.White;

            // ====== Đổ dữ liệu combobox ======
            cboTuyChon.Items.Clear();
            cboTuyChon.Items.Add("Doanh thu theo tháng"); // Đã bỏ (CURSOR) trong tên hiển thị
            cboTuyChon.Items.Add("Số lượt mượn sách theo tháng");
            cboTuyChon.SelectedIndex = 0;

            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.ReadOnly = true;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (cboTuyChon.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại thống kê!", "Thông báo");
                return;
            }

            string option = cboTuyChon.SelectedItem.ToString();

            // Clear data trước khi load mới
            dgvBaoCao.DataSource = null;

            try
            {
                if (option.StartsWith("Doanh thu"))
                {
                    LoadBaoCao_DoanhThuTheoThang();
                }
                else if (option.StartsWith("Số lượt mượn"))
                {
                    LoadBaoCao_LuotMuonTheoThang();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê: " + ex.Message, "Lỗi");
            }
        }

        // ====== BÁO CÁO DOANH THU THEO THÁNG (SỬ DỤNG SET-BASED QUERY TƯƠNG ĐƯƠNG) ======
        private void LoadBaoCao_DoanhThuTheoThang()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_BaoCao_DoanhThuTheoThang_Cursor", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBaoCao.DataSource = dt;

                if (dgvBaoCao.Columns.Contains("Thang"))
                    dgvBaoCao.Columns["Thang"].HeaderText = "Tháng";

                if (dgvBaoCao.Columns.Contains("TongDoanhThu")) // Tên cột trả về từ SP
                {
                    dgvBaoCao.Columns["TongDoanhThu"].HeaderText = "Tổng doanh thu (VNĐ)";
                    dgvBaoCao.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0"; // Định dạng tiền tệ
                }
            }
        }

        // ====== BÁO CÁO SỐ LƯỢT MƯỢN THEO THÁNG ======
        private void LoadBaoCao_LuotMuonTheoThang()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_BaoCao_LuotMuonTheoThang", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBaoCao.DataSource = dt;

                if (dgvBaoCao.Columns.Contains("Thang"))
                {
                    dgvBaoCao.Columns["Thang"].HeaderText = "Tháng";
                    dgvBaoCao.Columns["Thang"].Width = 80;
                }
                if (dgvBaoCao.Columns.Contains("SoLuotMuon"))
                {
                    dgvBaoCao.Columns["SoLuotMuon"].HeaderText = "Số lượt mượn";
                }
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            // vì form đang nằm trong child panel nên chỉ Close() nó là được
            this.Close();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phần Report sẽ triển khai sau.", "Thông báo");
        }
    }
}