using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    public partial class FormMain : Form
    {
        // Logo panel bên trái
        private PictureBox _picLogo;

        // Thông tin nhân viên
        private string _hoTen = "Cảnh";
        private string _taiKhoan = "admin";
        private string _role = "ADMIN";

        // Trạng thái submenu
        private bool _heThongCollapsed = true;
        private bool _danhMucCollapsed = true;
        private bool _timKiemCollapsed = true;
        private bool _khoCollapsed = true;

        // Footer
        private Panel _panelFooter;
        private Label _lblFooter;

        private Form _currentChildForm;

        public FormMain()
        {
            InitializeComponent();

            CreateLogoArea();        // logo HUIT trên menu trái
            CreateFooter();          // footer dưới
            SetupBackground();       // hình nền + chữ tiêu đề

            this.Resize += (s, e) => CenterTitles();
        }

        // ---------------- OPEN CHILD FORM ------------------
        private void OpenChildForm(Form childForm)
        {
            if (_currentChildForm != null)
                _currentChildForm.Close();

            _currentChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMain.Controls.Clear();
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        // --------------------- LOAD FORM ---------------------
        public void SetThongTinNhanVien(string hoTen, string taiKhoan, string role)
        {
            _hoTen = hoTen;
            _taiKhoan = taiKhoan;
            _role = role;

            lblNhanVien.Text = "Nhân viên: " + hoTen;
            lblTaiKhoan.Text = "Tài khoản: " + taiKhoan;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblNhanVien.Text = "Nhân viên: " + _hoTen;
            lblTaiKhoan.Text = "Tài khoản: " + _taiKhoan;

            panelSubHeThong.Height = 0;
            panelSubDanhMuc.Height = 0;
            panelSubTimKiem.Height = 0;
            panelSubKho.Height = 0;

            _heThongCollapsed = true;
            _danhMucCollapsed = true;
            _timKiemCollapsed = true;
            _khoCollapsed = true;
            lblTkDocGia.Visible = false;

            StyleMenuLabel(lblMenuHeThong);
            StyleMenuLabel(lblMenuDanhMuc);
            StyleMenuLabel(lblMenuMuonTra);
            StyleMenuLabel(lblMenuTimKiem);
            StyleMenuLabel(lblMenuBaoCao);
            StyleMenuLabel(lblMenuTroGiup);
            StyleMenuLabel(lblMenuKho);

            StyleSubLabel(lblSubTaoTaiKhoan);
            StyleSubLabel(lblSubDoiMatKhau);
            StyleSubLabel(lblSubDangXuat);
            StyleSubLabel(lblSubThoat);

            StyleSubLabel(lblDmDocGia);
            StyleSubLabel(lblDmNhanVien);
            StyleSubLabel(lblDmTaiLieu);
            StyleSubLabel(lblDmTheLoai);
            StyleSubLabel(lblDmTacGia);
            StyleSubLabel(lblDmNhaXuatBan);
            StyleSubLabel(lblTkTaiLieu);
            StyleSubLabel(lblTkDocGia);
            StyleSubLabel(lblTkNhanVien);

            StyleSubLabel(lblSubDmKho); // <--- STYLE SUB-LABEL KHO
            StyleSubLabel(lblSubPhieuPhat); // <--- STYLE SUB-LABEL PHIẾU PHẠT

            ApplyPermissions();
            CenterTitles();
        }

        // PHƯƠNG THỨC ÁP DỤNG PHÂN QUYỀN THEO YÊU CẦU
        private void ApplyPermissions()
        {
            // Kiểm tra nếu vai trò không phải là ADMIN
            if (_role != "ADMIN")
            {
                // 1. HỆ THỐNG: Ẩn các chức năng quản trị
                lblSubTaoTaiKhoan.Visible = false;
                lblSubDoiMatKhau.Visible = false;

                // 2. DANH MỤC: Ẩn quản lý Nhân Viên
                lblDmNhanVien.Visible = false;

                // 3. KHO: ẨN MENU KHO VÀ SUB MENU (CHỈ ADMIN MỚI ĐƯỢC THAO TÁC)
                lblMenuKho.Visible = false;
                panelSubKho.Visible = false;

                // 4. TÌM KIẾM: Ẩn tìm kiếm Nhân viên (và Độc giả)
                lblTkNhanVien.Visible = false;
                lblTkDocGia.Visible = false;
            }
        }

        // -------------------- BACKGROUND TITLE ---------------------
        private Label _lblTitle;
        private Label _lblThucHien;
        private Label _lblGVHuongDan;

        private void SetupBackground()
        {
            string bgPath = Path.Combine(Application.StartupPath, "thu_vien.png");
            if (!File.Exists(bgPath))
                bgPath = Path.Combine(Application.StartupPath, @"..\..\thu_vien.png");

            if (File.Exists(bgPath))
            {
                panelMain.BackgroundImage = Image.FromFile(bgPath);
                panelMain.BackgroundImageLayout = ImageLayout.Stretch;
            }

            _lblTitle = new Label
            {
                AutoSize = true,
                Text = "Đồ án: Quản lý Hệ Thống Thư Viện Sách",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };

            _lblThucHien = new Label
            {
                AutoSize = true,
                Text = "Thực hiện bởi: Sinh Viên",
                Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };

            _lblGVHuongDan = new Label
            {
                AutoSize = true,
                Text = "GV hướng dẫn: Nguyễn Thế Hữu",
                Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };

            panelMain.Controls.Add(_lblTitle);
            panelMain.Controls.Add(_lblThucHien);
            panelMain.Controls.Add(_lblGVHuongDan);
        }

        private void CenterTitles()
        {
            if (_lblTitle == null) return;

            _lblTitle.Left = (panelMain.Width - _lblTitle.Width) / 2;
            _lblTitle.Top = panelMain.Height / 4;

            _lblThucHien.Left = (panelMain.Width / 2) - _lblThucHien.Width - 40;
            _lblGVHuongDan.Left = (panelMain.Width / 2) + 40;

            _lblThucHien.Top = _lblGVHuongDan.Top = _lblTitle.Bottom + 10;
        }

        // ------------------ LOGO HUIT -------------------
        private void CreateLogoArea()
        {
            Panel logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            _picLogo = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            string logoPath = Path.Combine(Application.StartupPath, "logo_huit.png");
            if (!File.Exists(logoPath))
                logoPath = Path.Combine(Application.StartupPath, @"..\..\logo_huit.png");

            if (File.Exists(logoPath))
                _picLogo.Image = Image.FromFile(logoPath);

            logoPanel.Controls.Add(_picLogo);

            panelMenu.Controls.Add(logoPanel);
            panelMenu.Controls.SetChildIndex(logoPanel, panelMenu.Controls.Count - 1);
        }

        // ------------------ FOOTER ------------------
        private void CreateFooter()
        {
            _panelFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            _lblFooter = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Thư viện trường đại học Công Thương TP.HCM",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _panelFooter.Controls.Add(_lblFooter);

            this.Controls.Add(_panelFooter);
        }

        // ---------------- STYLE MENU LABEL ----------------
        private void StyleMenuLabel(Label lbl)
        {
            lbl.ForeColor = Color.White;
            lbl.BackColor = Color.FromArgb(0, 120, 215);
            lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl.Cursor = Cursors.Hand;
        }

        private void StyleSubLabel(Label lbl)
        {
            lbl.ForeColor = Color.White;
            lbl.BackColor = Color.FromArgb(0, 140, 235);
            lbl.Font = new Font("Segoe UI", 9F);
            lbl.Cursor = Cursors.Hand;
        }

        // ---------------- BUTTON EXIT ----------------
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ---------------- SUBMENU HỆ THỐNG ----------------
        private void lblMenuHeThong_Click(object sender, EventArgs e)
        {
            menuHeThongTimer.Start();
        }

        private void menuHeThongTimer_Tick(object sender, EventArgs e)
        {
            int maxHeight = 4 * 25;

            if (_heThongCollapsed)
            {
                panelSubHeThong.Height += 10;
                if (panelSubHeThong.Height >= maxHeight)
                {
                    panelSubHeThong.Height = maxHeight;
                    menuHeThongTimer.Stop();
                    _heThongCollapsed = false;
                }
            }
            else
            {
                panelSubHeThong.Height -= 10;
                if (panelSubHeThong.Height <= 0)
                {
                    panelSubHeThong.Height = 0;
                    menuHeThongTimer.Stop();
                    _heThongCollapsed = true;
                }
            }
        }

        // ---------------- SUBMENU DANH MỤC ----------------
        private void lblMenuDanhMuc_Click(object sender, EventArgs e)
        {
            menuDanhMucTimer.Start();
        }

        private void menuDanhMucTimer_Tick(object sender, EventArgs e)
        {
            int maxHeight = 6 * 25;

            if (_danhMucCollapsed)
            {
                panelSubDanhMuc.Height += 10;
                if (panelSubDanhMuc.Height >= maxHeight)
                {
                    panelSubDanhMuc.Height = maxHeight;
                    menuDanhMucTimer.Stop();
                    _danhMucCollapsed = false;
                }
            }
            else
            {
                panelSubDanhMuc.Height -= 10;
                if (panelSubDanhMuc.Height <= 0)
                {
                    panelSubDanhMuc.Height = 0;
                    menuDanhMucTimer.Stop();
                    _danhMucCollapsed = true;
                }
            }
        }

        // ---------------- CLICK SUBMENU HỆ THỐNG ----------------
        private void lblSubTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UCTaoTaiKhoan());
        }

        private void lblSubDoiMatKhau_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UCDoiMatKhau());
        }

        private void OpenChildControl(UserControl childControl)
        {
            panelMain.Controls.Clear();
            childControl.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childControl);
        }

        // Forms_QuanLyThuVien/Forms_QuanLyThuVien/FormMain.cs

        private void lblSubDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất tài khoản?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1. Đóng tất cả các form con đang mở (nếu có)
                if (_currentChildForm != null)
                    _currentChildForm.Close();

                // 2. Ẩn form chính hiện tại (FormMain)
                this.Hide();

                // 3. Khởi tạo một form đăng nhập mới
                FormLogin frmLogin = new FormLogin();

                // 4. Hiển thị form đăng nhập. (Sử dụng Show() để không chặn FormMain)
                frmLogin.Show();

                // LƯU Ý: Không dùng this.Close() ở đây.
            }
        }


        private void lblSubThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ---------------- CLICK SUBMENU DANH MỤC ----------------
        private void lblDmDocGia_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_DocGia());
        }

        private void lblDmNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_NhanVien());
        }

        private void lblDmTaiLieu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_TaiLieu());
        }

        private void lblDmTheLoai_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_TheLoai());
        }

        private void lblDmTacGia_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_TacGia());
        }

        private void lblDmNhaXuatBan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_NhaXuatBan());
        }

        // ---------------- CLICK SUBMENU MƯỢN TRẢ----------------
        private void lblMenuMuonTra_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_MuonTra());
        }

        // ---------------- MENU TÌM KIẾM ----------------
        private void lblMenuTimKiem_Click(object sender, EventArgs e)
        {
            menuTimKiemTimer.Start();
        }
        private void menuTimKiemTimer_Tick(object sender, EventArgs e)
        {
            int maxHeight = 3 * 25;   // 3 dòng: tài liệu, độc giả, nhân viên

            if (_timKiemCollapsed)
            {
                panelSubTimKiem.Height += 10;
                if (panelSubTimKiem.Height >= maxHeight)
                {
                    panelSubTimKiem.Height = maxHeight;
                    menuTimKiemTimer.Stop();
                    _timKiemCollapsed = false;
                }
            }
            else
            {
                panelSubTimKiem.Height -= 10;
                if (panelSubTimKiem.Height <= 0)
                {
                    panelSubTimKiem.Height = 0;
                    menuTimKiemTimer.Stop();
                    _timKiemCollapsed = true;
                }
            }
        }
        // --------- SUBMENU TÌM KIẾM ---------
        private void lblTkTaiLieu_Click(object sender, EventArgs e)
        {
            // Tìm kiếm tài liệu
            OpenChildForm(new Frm_TimKiemTaiLieu());
        }
        private void lblTkNhanVien_Click(object sender, EventArgs e)
        {
            // Tìm kiếm nhân viên
            OpenChildForm(new Frm_TimKiemNhanVien());
        }

        private void lblTkDocGia_Click(object sender, EventArgs e)
        {

        }
        // ---------------- MENU BÁO CÁO ----------------
        private void lblMenuBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_BaoCaoThongKe());
        }
        // --------- FIX Designer calling missing handler ---------
        private void lblMenuBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            // Gọi lại handler thật
            lblMenuBaoCao_Click(sender, e);
        }

        // ---------------- MENU TRỢ GIÚP ----------------
        private void lblMenuTroGiup_Click(object sender, EventArgs e)
        {
            Form_HoTro fHoTro = new Form_HoTro();
            fHoTro.ShowDialog();
        }



        // ---------------- MENU KHO ----------------
        private void lblMenuKho_Click(object sender, EventArgs e)
        {
            menuKhoTimer.Start();
        }

        private void menuKhoTimer_Tick(object sender, EventArgs e)
        {
            // 3 dòng con: Danh mục Kho, Phiếu Mượn/Trả, Phiếu Phạt
            int maxHeight = 2 * 25;

            if (_khoCollapsed)
            {
                panelSubKho.Height += 10;
                if (panelSubKho.Height >= maxHeight)
                {
                    panelSubKho.Height = maxHeight;
                    menuKhoTimer.Stop();
                    _khoCollapsed = false;
                }
            }
            else
            {
                panelSubKho.Height -= 10;
                if (panelSubKho.Height <= 0)
                {
                    panelSubKho.Height = 0;
                    menuKhoTimer.Stop();
                    _khoCollapsed = true;
                }
            }
        }

        // ---------------- CLICK SUBMENU KHO ----------------
        // Giả định bạn sẽ tạo Frm_Kho.cs và Frm_PhieuPhat.cs mới.

        // 1. Danh mục Kho (CRUD KHO table)
        private void lblSubDmKho_Click(object sender, EventArgs e)
        {
            // Cần tạo Form Frm_Kho.cs mới
            OpenChildForm(new Frm_Kho());
        }

        // 2. Phiếu Phạt
        private void lblSubPhieuPhat_Click(object sender, EventArgs e)
        {
            // Giả định bạn sẽ tạo Form Frm_PhieuPhat.cs mới
            OpenChildForm(new Frm_PhieuPhat());
        }


    }
}
