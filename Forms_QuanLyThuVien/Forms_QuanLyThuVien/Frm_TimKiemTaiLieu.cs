using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Forms_QuanLyThuVien
{
    public partial class Frm_TimKiemTaiLieu : Form
    {
        // Đọc chuỗi kết nối từ App.config
        private readonly string _connectionString =
   ConfigurationManager.ConnectionStrings["QLThuVien"].ConnectionString;

        // ============ THUỘC TÍNH PUBLIC ĐỂ TRẢ VỀ KẾT QUẢ CHO FORM GỌI ============
        public string SelectedMaSach { get; private set; }
        public string SelectedTenSach { get; private set; }
        // =========================================================================

        public Frm_TimKiemTaiLieu()
        {
            InitializeComponent();
            // Gán sự kiện Double Click cho lưới ngay trong code để đảm bảo
            this.dgvKetQua.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKetQua_CellDoubleClick);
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

            // Load toàn bộ dữ liệu khi mở form (tương tự LoadAllNhanVien)
            LoadAllTaiLieu();

            FormatGrid();
        }

        private void LoadAllTaiLieu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Sach_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKetQua.DataSource = dt;
                    FormatGrid(); // Format lại grid sau khi fill data
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài liệu:\n" + ex.Message,
                 "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvKetQua.DataSource = null;
            }
        }

        private void FormatGrid()
        {
            if (dgvKetQua.Columns.Count == 0) return;

            // Giả định tên cột khớp với output của sp_Sach_SelectAll
            dgvKetQua.Columns["MASACH"].HeaderText = "Mã TL";
            dgvKetQua.Columns["TENSACH"].HeaderText = "Tên tài liệu";
            dgvKetQua.Columns["NAMXB"].HeaderText = "Năm XB";
            dgvKetQua.Columns["GIA"].HeaderText = "Giá";
            dgvKetQua.Columns["SOLUONG"].HeaderText = "SL";
            dgvKetQua.Columns["MATL"].HeaderText = "Mã TL";
            dgvKetQua.Columns["MATG"].HeaderText = "Mã TG";
            dgvKetQua.Columns["MANXB"].HeaderText = "Mã NXB";
            dgvKetQua.Columns["MAKHO"].HeaderText = "Mã kho";

            dgvKetQua.Columns["GIA"].DefaultCellStyle.Format = "N0";
        }


        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTuKhoa.Text.Trim();

            // Xác định kiểu tìm kiếm (1: Mã sách, 2: Tên sách)
            int option = rdoMaSach.Checked ? 1 : 2;

            // Nếu không nhập gì -> load hết
            if (string.IsNullOrEmpty(keyword))
            {
                LoadAllTaiLieu();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                // Sử dụng Stored Procedure chung cho tìm kiếm
                using (SqlCommand cmd = new SqlCommand("sp_Sach_TimKiem", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Option là INT
                    cmd.Parameters.Add("@Option", SqlDbType.Int).Value = option;

                    // Keyword là NVARCHAR (dùng NVARCHAR(200) cho tên sách)
                    cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 200).Value = keyword;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKetQua.DataSource = dt;
                    FormatGrid(); // Format lại grid sau khi fill data

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Không tìm thấy tài liệu nào phù hợp!", "Kết quả");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi");
            }
        }

        // ============ HÀM XỬ LÝ CHỌN TÀI LIỆU ============
        private void PerformSelection()
        {
            if (dgvKetQua.CurrentRow == null || dgvKetQua.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một tài liệu trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvKetQua.CurrentRow;

            // Lấy Mã Sách và Tên Sách từ dòng được chọn
            SelectedMaSach = row.Cells["MASACH"].Value?.ToString();
            SelectedTenSach = row.Cells["TENSACH"].Value?.ToString();

            // Kiểm tra tính hợp lệ
            if (string.IsNullOrWhiteSpace(SelectedMaSach))
            {
                MessageBox.Show("Không thể lấy Mã Tài liệu. Vui lòng kiểm tra dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Đặt DialogResult là OK để form gọi (Frm_MuonTra) biết có dữ liệu được chọn
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Sự kiện Double Click để chọn nhanh
        private void dgvKetQua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                PerformSelection();
            }
        }

        // ============ NÚT CHỌN (Giả định bạn đã thêm nút này trong Designer) ============
        private void btnChon_Click(object sender, EventArgs e)
        {
            PerformSelection();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}