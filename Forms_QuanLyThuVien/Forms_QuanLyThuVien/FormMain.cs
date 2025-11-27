using System;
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
        private string _hoTen = "Minh";
        private string _taiKhoan = "admin";

        // Trạng thái submenu
        private bool _heThongCollapsed = true;
        private bool _danhMucCollapsed = true;
        private bool _timKiemCollapsed = true;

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
        public void SetThongTinNhanVien(string hoTen, string taiKhoan)
        {
            _hoTen = hoTen;
            _taiKhoan = taiKhoan;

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

            _heThongCollapsed = true;
            _danhMucCollapsed = true;
            _timKiemCollapsed = true;
            lblTkDocGia.Visible = false;

            StyleMenuLabel(lblMenuHeThong);
            StyleMenuLabel(lblMenuDanhMuc);
            StyleMenuLabel(lblMenuMuonTra);
            StyleMenuLabel(lblMenuTimKiem);
            StyleMenuLabel(lblMenuBaoCao);
            StyleMenuLabel(lblMenuTroGiup);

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

            CenterTitles();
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
                Text = "Đồ án: Quản lý Hệ Thống Thư Viện",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };

            _lblThucHien = new Label
            {
                AutoSize = true,
                Text = "Thực hiện bởi: Nhóm 3",
                Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };

            _lblGVHuongDan = new Label
            {
                AutoSize = true,
                Text = "GV hướng dẫn: Phan Thị Tài",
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

        private void lblSubDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất tài khoản?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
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
            MessageBox.Show("Màn hình Danh Mục - Thể loại");
        }

        private void lblDmTacGia_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Màn hình Danh Mục - Tác giả");
        }

        private void lblDmNhaXuatBan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Màn hình Danh Mục - Nhà xuất bản");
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

    }
}
