using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_BaoCaoThongKe : Form
    {
        private readonly string _connectionString =
            @"Data Source=DESKTOP-GP52F5J;Initial Catalog=QL_THUVIEN;Integrated Security=True";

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

            // ====== Đổ dữ liệu combobox ======
            cboTuyChon.Items.Clear();
            cboTuyChon.Items.Add("Doanh thu theo tháng (CURSOR)");
            cboTuyChon.Items.Add("Số lượt mượn sách theo tháng");
            cboTuyChon.SelectedIndex = 0;

            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (cboTuyChon.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại thống kê!", "Thông báo");
                return;
            }

            string option = cboTuyChon.SelectedItem.ToString();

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
        // ====== GỌI PROC CÓ CURSOR ======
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

                if (dgvBaoCao.Columns.Contains("THANG"))
                    dgvBaoCao.Columns["THANG"].HeaderText = "Tháng";

                if (dgvBaoCao.Columns.Contains("TONGDOANHTHU"))
                    dgvBaoCao.Columns["TONGDOANHTHU"].HeaderText = "Tổng doanh thu";
            }
        }
        private void LoadBaoCao_LuotMuonTheoThang()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_BaoCao_LuotMuonTheoThang", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBaoCao.AutoGenerateColumns = true;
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
