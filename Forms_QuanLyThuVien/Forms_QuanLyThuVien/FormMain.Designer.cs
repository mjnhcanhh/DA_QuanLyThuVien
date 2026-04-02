using System.Drawing;
using System.Windows.Forms;

namespace Forms_QuanLyThuVien
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        // Submenu Danh Mục
        private Panel panelSubDanhMuc;
        private Label lblDmDocGia;
        private Label lblDmNhanVien;
        private Label lblDmTaiLieu;
        private Label lblDmTheLoai;
        private Label lblDmTacGia;
        private Label lblDmNhaXuatBan;

        // ==== submenu Tìm kiếm ====
        private Panel panelSubTimKiem;
        private Label lblTkTaiLieu;
        private Label lblTkDocGia;
        private Label lblTkNhanVien;

        // Menu / layout
        private Panel panelMenu;
        private Panel panelTop;
        private Panel panelMain;

        // menu chính
        private Label lblMenuHeThong;
        private Label lblMenuDanhMuc;
        private Label lblMenuMuonTra;
        private Label lblMenuTimKiem;
        private Label lblMenuBaoCao;
        private Label lblMenuTroGiup;

        // submenu Hệ Thống
        private Panel panelSubHeThong;
        private Label lblSubThoat;
        private Label lblSubDangXuat;
        private Label lblSubDoiMatKhau;
        private Label lblSubTaoTaiKhoan;

        // submenu KHO (MỚI)
        private Label lblMenuKho;
        private Panel panelSubKho;
        private Label lblSubDmKho;
        private Label lblSubPhieuPhat;

        // top bar
        private Button btnThoat;
        private Label lblNhanVien;
        private Label lblTaiKhoan;

        // timers
        private Timer menuHeThongTimer;
        private Timer menuDanhMucTimer;
        private Timer menuTimKiemTimer;
        private Timer menuKhoTimer; // <-- TIMER MỚI

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.lblMenuTroGiup = new System.Windows.Forms.Label();
            this.lblMenuBaoCao = new System.Windows.Forms.Label();
            this.panelSubTimKiem = new System.Windows.Forms.Panel();
            this.lblTkNhanVien = new System.Windows.Forms.Label();
            this.lblTkDocGia = new System.Windows.Forms.Label();
            this.lblTkTaiLieu = new System.Windows.Forms.Label();
            this.lblMenuTimKiem = new System.Windows.Forms.Label();
            this.lblMenuMuonTra = new System.Windows.Forms.Label();
            this.panelSubDanhMuc = new System.Windows.Forms.Panel();
            this.lblDmNhaXuatBan = new System.Windows.Forms.Label();
            this.lblDmTacGia = new System.Windows.Forms.Label();
            this.lblDmTheLoai = new System.Windows.Forms.Label();
            this.lblDmTaiLieu = new System.Windows.Forms.Label();
            this.lblDmNhanVien = new System.Windows.Forms.Label();
            this.lblDmDocGia = new System.Windows.Forms.Label();
            this.lblMenuDanhMuc = new System.Windows.Forms.Label();
            this.panelSubHeThong = new System.Windows.Forms.Panel();
            this.lblSubThoat = new System.Windows.Forms.Label();
            this.lblSubDangXuat = new System.Windows.Forms.Label();
            this.lblSubDoiMatKhau = new System.Windows.Forms.Label();
            this.lblSubTaoTaiKhoan = new System.Windows.Forms.Label();
            this.lblMenuHeThong = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.menuHeThongTimer = new System.Windows.Forms.Timer(this.components);
            this.menuDanhMucTimer = new System.Windows.Forms.Timer(this.components);
            this.menuTimKiemTimer = new System.Windows.Forms.Timer(this.components);

            // Khai báo và khởi tạo components mới cho KHO
            this.lblMenuKho = new System.Windows.Forms.Label();
            this.panelSubKho = new System.Windows.Forms.Panel();
            this.lblSubDmKho = new System.Windows.Forms.Label();
            this.lblSubPhieuPhat = new System.Windows.Forms.Label();
            this.menuKhoTimer = new System.Windows.Forms.Timer(this.components);

            this.panelMenu.SuspendLayout();
            this.panelSubTimKiem.SuspendLayout();
            this.panelSubDanhMuc.SuspendLayout();
            this.panelSubHeThong.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelSubKho.SuspendLayout(); // <-- THÊM KHỞI TẠO SUB KHO
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            // Sửa đổi thứ tự controls để thêm KHO
            this.panelMenu.Controls.Add(this.lblMenuTroGiup);
            this.panelMenu.Controls.Add(this.lblMenuBaoCao);
            this.panelMenu.Controls.Add(this.panelSubTimKiem);
            this.panelMenu.Controls.Add(this.lblMenuTimKiem);

            // THÊM KHO MENU
            this.panelMenu.Controls.Add(this.panelSubKho);
            this.panelMenu.Controls.Add(this.lblMenuKho);

            this.panelMenu.Controls.Add(this.lblMenuMuonTra); // Giữ lại Mượn Trả
            this.panelMenu.Controls.Add(this.panelSubDanhMuc);
            this.panelMenu.Controls.Add(this.lblMenuDanhMuc);
            this.panelMenu.Controls.Add(this.panelSubHeThong);
            this.panelMenu.Controls.Add(this.lblMenuHeThong);

            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(202, 561);
            this.panelMenu.TabIndex = 0;
            // 
            // lblMenuTroGiup
            // 
            this.lblMenuTroGiup.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuTroGiup.Location = new System.Drawing.Point(0, 405); // Điều chỉnh vị trí sau KHO (ví dụ: 360 + 45 = 405)
            this.lblMenuTroGiup.Name = "lblMenuTroGiup";
            this.lblMenuTroGiup.Size = new System.Drawing.Size(202, 45);
            this.lblMenuTroGiup.TabIndex = 0;
            this.lblMenuTroGiup.Text = "   Trợ Giúp";
            this.lblMenuTroGiup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuTroGiup.Click += new System.EventHandler(this.lblMenuTroGiup_Click);
            // 
            // lblMenuBaoCao
            // 
            this.lblMenuBaoCao.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuBaoCao.Location = new System.Drawing.Point(0, 360); // Điều chỉnh vị trí sau KHO (ví dụ: 315 + 45 = 360)
            this.lblMenuBaoCao.Name = "lblMenuBaoCao";
            this.lblMenuBaoCao.Size = new System.Drawing.Size(202, 45);
            this.lblMenuBaoCao.TabIndex = 1;
            this.lblMenuBaoCao.Text = "   Báo Cáo Thống Kê";
            this.lblMenuBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuBaoCao.Click += new System.EventHandler(this.lblMenuBaoCaoThongKe_Click);
            // 
            // panelSubTimKiem
            // 
            this.panelSubTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(235)))));
            this.panelSubTimKiem.Controls.Add(this.lblTkNhanVien);
            this.panelSubTimKiem.Controls.Add(this.lblTkDocGia);
            this.panelSubTimKiem.Controls.Add(this.lblTkTaiLieu);
            this.panelSubTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSubTimKiem.Location = new System.Drawing.Point(0, 360); // Điều chỉnh vị trí
            this.panelSubTimKiem.Name = "panelSubTimKiem";
            this.panelSubTimKiem.Size = new System.Drawing.Size(202, 0);
            this.panelSubTimKiem.TabIndex = 11;
            // 
            // lblTkNhanVien
            // 
            this.lblTkNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTkNhanVien.Location = new System.Drawing.Point(0, 50);
            this.lblTkNhanVien.Name = "lblTkNhanVien";
            this.lblTkNhanVien.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblTkNhanVien.Size = new System.Drawing.Size(202, 25);
            this.lblTkNhanVien.TabIndex = 2;
            this.lblTkNhanVien.Text = "★ Tìm kiếm nhân viên";
            this.lblTkNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTkNhanVien.Click += new System.EventHandler(this.lblTkNhanVien_Click);
            // 
            // lblTkDocGia
            // 
            this.lblTkDocGia.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTkDocGia.Location = new System.Drawing.Point(0, 25);
            this.lblTkDocGia.Name = "lblTkDocGia";
            this.lblTkDocGia.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblTkDocGia.Size = new System.Drawing.Size(202, 25);
            this.lblTkDocGia.TabIndex = 1;
            this.lblTkDocGia.Text = "★ Tìm kiếm độc giả";
            this.lblTkDocGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTkDocGia.Click += new System.EventHandler(this.lblTkDocGia_Click);
            // 
            // lblTkTaiLieu
            // 
            this.lblTkTaiLieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTkTaiLieu.Location = new System.Drawing.Point(0, 0);
            this.lblTkTaiLieu.Name = "lblTkTaiLieu";
            this.lblTkTaiLieu.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblTkTaiLieu.Size = new System.Drawing.Size(202, 25);
            this.lblTkTaiLieu.TabIndex = 0;
            this.lblTkTaiLieu.Text = "★ Tìm kiếm tài liệu";
            this.lblTkTaiLieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTkTaiLieu.Click += new System.EventHandler(this.lblTkTaiLieu_Click);
            // 
            // lblMenuTimKiem
            // 
            this.lblMenuTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuTimKiem.Location = new System.Drawing.Point(0, 315); // Điều chỉnh vị trí
            this.lblMenuTimKiem.Name = "lblMenuTimKiem";
            this.lblMenuTimKiem.Size = new System.Drawing.Size(202, 45);
            this.lblMenuTimKiem.TabIndex = 2;
            this.lblMenuTimKiem.Text = "   Tìm Kiếm";
            this.lblMenuTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuTimKiem.Click += new System.EventHandler(this.lblMenuTimKiem_Click);
            // 
            // lblMenuMuonTra
            // 
            this.lblMenuMuonTra.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuMuonTra.Location = new System.Drawing.Point(0, 270); // Điều chỉnh vị trí
            this.lblMenuMuonTra.Name = "lblMenuMuonTra";
            this.lblMenuMuonTra.Size = new System.Drawing.Size(202, 45);
            this.lblMenuMuonTra.TabIndex = 3;
            this.lblMenuMuonTra.Text = "   Mượn - Trả";
            this.lblMenuMuonTra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuMuonTra.Click += new System.EventHandler(this.lblMenuMuonTra_Click);

            // 
            // panelSubKho (MỚI)
            // 
            this.panelSubKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(235)))));
            this.panelSubKho.Controls.Add(this.lblSubPhieuPhat);
            this.panelSubKho.Controls.Add(this.lblSubDmKho);
            this.panelSubKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSubKho.Location = new System.Drawing.Point(0, 225); // Vị trí sau lblMenuKho
            this.panelSubKho.Name = "panelSubKho";
            this.panelSubKho.Size = new System.Drawing.Size(202, 0);
            this.panelSubKho.TabIndex = 13;
            // 
            // lblSubPhieuPhat (MỚI)
            // 
            this.lblSubPhieuPhat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubPhieuPhat.Location = new System.Drawing.Point(0, 25);
            this.lblSubPhieuPhat.Name = "lblSubPhieuPhat";
            this.lblSubPhieuPhat.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblSubPhieuPhat.Size = new System.Drawing.Size(202, 25);
            this.lblSubPhieuPhat.TabIndex = 1;
            this.lblSubPhieuPhat.Text = "★ Phiếu Phạt";
            this.lblSubPhieuPhat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubPhieuPhat.Click += new System.EventHandler(this.lblSubPhieuPhat_Click);
            // 
            // lblSubDmKho (MỚI)
            // 
            this.lblSubDmKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubDmKho.Location = new System.Drawing.Point(0, 0);
            this.lblSubDmKho.Name = "lblSubDmKho";
            this.lblSubDmKho.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblSubDmKho.Size = new System.Drawing.Size(202, 25);
            this.lblSubDmKho.TabIndex = 0;
            this.lblSubDmKho.Text = "★ Danh mục Kho";
            this.lblSubDmKho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubDmKho.Click += new System.EventHandler(this.lblSubDmKho_Click);

            // 
            // lblMenuKho (MỚI)
            // 
            this.lblMenuKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuKho.Location = new System.Drawing.Point(0, 180); // Vị trí sau panelSubDanhMuc
            this.lblMenuKho.Name = "lblMenuKho";
            this.lblMenuKho.Size = new System.Drawing.Size(202, 45);
            this.lblMenuKho.TabIndex = 12;
            this.lblMenuKho.Text = "   Kho";
            this.lblMenuKho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuKho.Click += new System.EventHandler(this.lblMenuKho_Click);

            // 
            // panelSubDanhMuc
            // 
            this.panelSubDanhMuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(235)))));
            this.panelSubDanhMuc.Controls.Add(this.lblDmNhaXuatBan);
            this.panelSubDanhMuc.Controls.Add(this.lblDmTacGia);
            this.panelSubDanhMuc.Controls.Add(this.lblDmTheLoai);
            this.panelSubDanhMuc.Controls.Add(this.lblDmTaiLieu);
            this.panelSubDanhMuc.Controls.Add(this.lblDmNhanVien);
            this.panelSubDanhMuc.Controls.Add(this.lblDmDocGia);
            this.panelSubDanhMuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSubDanhMuc.Location = new System.Drawing.Point(0, 135);
            this.panelSubDanhMuc.Name = "panelSubDanhMuc";
            this.panelSubDanhMuc.Size = new System.Drawing.Size(202, 0);
            this.panelSubDanhMuc.TabIndex = 10;
            // 
            // lblDmNhaXuatBan
            // 
            this.lblDmNhaXuatBan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDmNhaXuatBan.Location = new System.Drawing.Point(0, 125);
            this.lblDmNhaXuatBan.Name = "lblDmNhaXuatBan";
            this.lblDmNhaXuatBan.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblDmNhaXuatBan.Size = new System.Drawing.Size(202, 25);
            this.lblDmNhaXuatBan.TabIndex = 0;
            this.lblDmNhaXuatBan.Text = "★ Nhà xuất bản";
            this.lblDmNhaXuatBan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDmNhaXuatBan.Click += new System.EventHandler(this.lblDmNhaXuatBan_Click);
            // 
            // lblDmTacGia
            // 
            this.lblDmTacGia.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDmTacGia.Location = new System.Drawing.Point(0, 100);
            this.lblDmTacGia.Name = "lblDmTacGia";
            this.lblDmTacGia.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblDmTacGia.Size = new System.Drawing.Size(202, 25);
            this.lblDmTacGia.TabIndex = 1;
            this.lblDmTacGia.Text = "★ Tác giả";
            this.lblDmTacGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDmTacGia.Click += new System.EventHandler(this.lblDmTacGia_Click);
            // 
            // lblDmTheLoai
            // 
            this.lblDmTheLoai.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDmTheLoai.Location = new System.Drawing.Point(0, 75);
            this.lblDmTheLoai.Name = "lblDmTheLoai";
            this.lblDmTheLoai.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblDmTheLoai.Size = new System.Drawing.Size(202, 25);
            this.lblDmTheLoai.TabIndex = 2;
            this.lblDmTheLoai.Text = "★ Thể loại";
            this.lblDmTheLoai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDmTheLoai.Click += new System.EventHandler(this.lblDmTheLoai_Click);
            // 
            // lblDmTaiLieu
            // 
            this.lblDmTaiLieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDmTaiLieu.Location = new System.Drawing.Point(0, 50);
            this.lblDmTaiLieu.Name = "lblDmTaiLieu";
            this.lblDmTaiLieu.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblDmTaiLieu.Size = new System.Drawing.Size(202, 25);
            this.lblDmTaiLieu.TabIndex = 3;
            this.lblDmTaiLieu.Text = "★ Tài liệu";
            this.lblDmTaiLieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDmTaiLieu.Click += new System.EventHandler(this.lblDmTaiLieu_Click);
            // 
            // lblDmNhanVien
            // 
            this.lblDmNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDmNhanVien.Location = new System.Drawing.Point(0, 25);
            this.lblDmNhanVien.Name = "lblDmNhanVien";
            this.lblDmNhanVien.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblDmNhanVien.Size = new System.Drawing.Size(202, 25);
            this.lblDmNhanVien.TabIndex = 4;
            this.lblDmNhanVien.Text = "★ Nhân viên";
            this.lblDmNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDmNhanVien.Click += new System.EventHandler(this.lblDmNhanVien_Click);
            // 
            // lblDmDocGia
            // 
            this.lblDmDocGia.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDmDocGia.Location = new System.Drawing.Point(0, 0);
            this.lblDmDocGia.Name = "lblDmDocGia";
            this.lblDmDocGia.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.lblDmDocGia.Size = new System.Drawing.Size(202, 25);
            this.lblDmDocGia.TabIndex = 5;
            this.lblDmDocGia.Text = "★ Độc giả";
            this.lblDmDocGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDmDocGia.Click += new System.EventHandler(this.lblDmDocGia_Click);
            // 
            // lblMenuDanhMuc
            // 
            this.lblMenuDanhMuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuDanhMuc.Location = new System.Drawing.Point(0, 90);
            this.lblMenuDanhMuc.Name = "lblMenuDanhMuc";
            this.lblMenuDanhMuc.Size = new System.Drawing.Size(202, 45);
            this.lblMenuDanhMuc.TabIndex = 4;
            this.lblMenuDanhMuc.Text = "   Danh Mục";
            this.lblMenuDanhMuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuDanhMuc.Click += new System.EventHandler(this.lblMenuDanhMuc_Click);
            // 
            // panelSubHeThong
            // 
            this.panelSubHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(235)))));
            this.panelSubHeThong.Controls.Add(this.lblSubThoat);
            this.panelSubHeThong.Controls.Add(this.lblSubDangXuat);
            this.panelSubHeThong.Controls.Add(this.lblSubDoiMatKhau);
            this.panelSubHeThong.Controls.Add(this.lblSubTaoTaiKhoan);
            this.panelSubHeThong.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSubHeThong.Location = new System.Drawing.Point(0, 45);
            this.panelSubHeThong.Name = "panelSubHeThong";
            this.panelSubHeThong.Size = new System.Drawing.Size(202, 0);
            this.panelSubHeThong.TabIndex = 6;
            // 
            // lblSubThoat
            // 
            this.lblSubThoat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubThoat.Location = new System.Drawing.Point(0, 75);
            this.lblSubThoat.Name = "lblSubThoat";
            this.lblSubThoat.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblSubThoat.Size = new System.Drawing.Size(202, 25);
            this.lblSubThoat.TabIndex = 0;
            this.lblSubThoat.Text = "★ Thoát";
            this.lblSubThoat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubThoat.Click += new System.EventHandler(this.lblSubThoat_Click);
            // 
            // lblSubDangXuat
            // 
            this.lblSubDangXuat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubDangXuat.Location = new System.Drawing.Point(0, 50);
            this.lblSubDangXuat.Name = "lblSubDangXuat";
            this.lblSubDangXuat.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblSubDangXuat.Size = new System.Drawing.Size(202, 25);
            this.lblSubDangXuat.TabIndex = 1;
            this.lblSubDangXuat.Text = "★ Đăng xuất";
            this.lblSubDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubDangXuat.Click += new System.EventHandler(this.lblSubDangXuat_Click);
            // 
            // lblSubDoiMatKhau
            // 
            this.lblSubDoiMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubDoiMatKhau.Location = new System.Drawing.Point(0, 25);
            this.lblSubDoiMatKhau.Name = "lblSubDoiMatKhau";
            this.lblSubDoiMatKhau.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblSubDoiMatKhau.Size = new System.Drawing.Size(202, 25);
            this.lblSubDoiMatKhau.TabIndex = 2;
            this.lblSubDoiMatKhau.Text = "★ Đổi mật khẩu";
            this.lblSubDoiMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubDoiMatKhau.Click += new System.EventHandler(this.lblSubDoiMatKhau_Click);
            // 
            // lblSubTaoTaiKhoan
            // 
            this.lblSubTaoTaiKhoan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubTaoTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.lblSubTaoTaiKhoan.Name = "lblSubTaoTaiKhoan";
            this.lblSubTaoTaiKhoan.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblSubTaoTaiKhoan.Size = new System.Drawing.Size(202, 25);
            this.lblSubTaoTaiKhoan.TabIndex = 3;
            this.lblSubTaoTaiKhoan.Text = "★ Tạo tài khoản";
            this.lblSubTaoTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubTaoTaiKhoan.Click += new System.EventHandler(this.lblSubTaoTaiKhoan_Click);
            // 
            // lblMenuHeThong
            // 
            this.lblMenuHeThong.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuHeThong.Location = new System.Drawing.Point(0, 0);
            this.lblMenuHeThong.Name = "lblMenuHeThong";
            this.lblMenuHeThong.Size = new System.Drawing.Size(202, 45);
            this.lblMenuHeThong.TabIndex = 7;
            this.lblMenuHeThong.Text = "   Hệ Thống";
            this.lblMenuHeThong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMenuHeThong.Click += new System.EventHandler(this.lblMenuHeThong_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(180)))));
            this.panelTop.Controls.Add(this.btnThoat);
            this.panelTop.Controls.Add(this.lblTaiKhoan);
            this.panelTop.Controls.Add(this.lblNhanVien);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(202, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(782, 60);
            this.panelTop.TabIndex = 1;
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThoat.BackColor = System.Drawing.Color.Red;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(738, 10);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(30, 25);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "X";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblTaiKhoan
            // 
            this.lblTaiKhoan.AutoSize = true;
            this.lblTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.lblTaiKhoan.Location = new System.Drawing.Point(15, 32);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Size = new System.Drawing.Size(97, 23);
            this.lblTaiKhoan.TabIndex = 3;
            this.lblTaiKhoan.Text = "Tài khoản: ";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNhanVien.ForeColor = System.Drawing.Color.White;
            this.lblNhanVien.Location = new System.Drawing.Point(15, 8);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(100, 23);
            this.lblNhanVien.TabIndex = 4;
            this.lblNhanVien.Text = "Nhân viên: ";
            // 
            // panelMain
            // 
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(202, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(782, 501);
            this.panelMain.TabIndex = 2;
            // 
            // menuHeThongTimer
            // 
            this.menuHeThongTimer.Interval = 10;
            this.menuHeThongTimer.Tick += new System.EventHandler(this.menuHeThongTimer_Tick);
            // 
            // menuDanhMucTimer
            // 
            this.menuDanhMucTimer.Interval = 10;
            this.menuDanhMucTimer.Tick += new System.EventHandler(this.menuDanhMucTimer_Tick);
            // 
            // menuTimKiemTimer
            // 
            this.menuTimKiemTimer.Interval = 10;
            this.menuTimKiemTimer.Tick += new System.EventHandler(this.menuTimKiemTimer_Tick);

            // 
            // menuKhoTimer (MỚI)
            // 
            this.menuKhoTimer.Interval = 10;
            this.menuKhoTimer.Tick += new System.EventHandler(this.menuKhoTimer_Tick);

            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelMenu);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thư viện";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelSubTimKiem.ResumeLayout(false);
            this.panelSubDanhMuc.ResumeLayout(false);
            this.panelSubHeThong.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSubKho.ResumeLayout(false); // <-- THÊM KHỞI TẠO SUB KHO
            this.ResumeLayout(false);

        }

        #endregion
    }
}