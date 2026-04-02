using System.Windows.Forms;
using System.Drawing;

namespace Forms_QuanLyThuVien
{
    partial class Frm_TaiLieu
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblMaSach = new System.Windows.Forms.Label();
            this.txtMaSach = new System.Windows.Forms.TextBox();
            this.lblTenSach = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.lblNamXB = new System.Windows.Forms.Label();
            this.txtNamXB = new System.Windows.Forms.TextBox();
            this.lblGia = new System.Windows.Forms.Label();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.lblMaTL = new System.Windows.Forms.Label();
            this.cboMaTL = new System.Windows.Forms.ComboBox();
            this.btnMoTL = new System.Windows.Forms.Button();
            this.lblMaTG = new System.Windows.Forms.Label();
            this.cboMaTG = new System.Windows.Forms.ComboBox();
            this.btnMoTG = new System.Windows.Forms.Button();
            this.lblMaNXB = new System.Windows.Forms.Label();
            this.cboMaNXB = new System.Windows.Forms.ComboBox();
            this.btnMoNXB = new System.Windows.Forms.Button();
            this.lblMaKho = new System.Windows.Forms.Label();
            this.cboMaKho = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.dgvTaiLieu = new System.Windows.Forms.DataGridView();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiLieu)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblMaSach
            // 
            this.lblMaSach.AutoSize = true;
            this.lblMaSach.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMaSach.Location = new System.Drawing.Point(20, 35);
            this.lblMaSach.Name = "lblMaSach";
            this.lblMaSach.Size = new System.Drawing.Size(61, 16);
            this.lblMaSach.Text = "Mã sách:";
            // 
            // txtMaSach
            // 
            this.txtMaSach.Location = new System.Drawing.Point(140, 32);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.Size = new System.Drawing.Size(250, 22);
            // 
            // lblTenSach
            // 
            this.lblTenSach.AutoSize = true;
            this.lblTenSach.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTenSach.Location = new System.Drawing.Point(20, 70);
            this.lblTenSach.Name = "lblTenSach";
            this.lblTenSach.Size = new System.Drawing.Size(66, 16);
            this.lblTenSach.Text = "Tên sách:";
            // 
            // txtTenSach
            // 
            this.txtTenSach.Location = new System.Drawing.Point(140, 67);
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.Size = new System.Drawing.Size(250, 22);
            // 
            // lblNamXB
            // 
            this.lblNamXB.AutoSize = true;
            this.lblNamXB.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblNamXB.Location = new System.Drawing.Point(20, 105);
            this.lblNamXB.Name = "lblNamXB";
            this.lblNamXB.Size = new System.Drawing.Size(92, 16);
            this.lblNamXB.Text = "Năm xuất bản:";
            // 
            // txtNamXB
            // 
            this.txtNamXB.Location = new System.Drawing.Point(140, 102);
            this.txtNamXB.Name = "txtNamXB";
            this.txtNamXB.Size = new System.Drawing.Size(250, 22);
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblGia.Location = new System.Drawing.Point(20, 140);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(31, 16);
            this.lblGia.Text = "Giá:";
            // 
            // txtGia
            // 
            this.txtGia.Location = new System.Drawing.Point(140, 137);
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(250, 22);
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblSoLuong.Location = new System.Drawing.Point(20, 175);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(63, 16);
            this.lblSoLuong.Text = "Số lượng:";
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Location = new System.Drawing.Point(140, 172);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(250, 22);
            // 
            // lblMaTL
            // 
            this.lblMaTL.AutoSize = true;
            this.lblMaTL.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMaTL.Location = new System.Drawing.Point(20, 210);
            this.lblMaTL.Name = "lblMaTL";
            this.lblMaTL.Size = new System.Drawing.Size(75, 16);
            this.lblMaTL.Text = "Mã thể loại:";
            // 
            // cboMaTL
            // 
            this.cboMaTL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaTL.Location = new System.Drawing.Point(140, 207);
            this.cboMaTL.Name = "cboMaTL";
            this.cboMaTL.Size = new System.Drawing.Size(210, 24);
            // 
            // btnMoTL
            // 
            this.btnMoTL.Location = new System.Drawing.Point(355, 206);
            this.btnMoTL.Name = "btnMoTL";
            this.btnMoTL.Size = new System.Drawing.Size(35, 26);
            this.btnMoTL.Text = "...";
            this.btnMoTL.UseVisualStyleBackColor = true;
            this.btnMoTL.Click += new System.EventHandler(this.btnMoTL_Click);
            // 
            // lblMaTG
            // 
            this.lblMaTG.AutoSize = true;
            this.lblMaTG.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMaTG.Location = new System.Drawing.Point(20, 245);
            this.lblMaTG.Name = "lblMaTG";
            this.lblMaTG.Size = new System.Drawing.Size(72, 16);
            this.lblMaTG.Text = "Mã tác giả:";
            // 
            // cboMaTG
            // 
            this.cboMaTG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaTG.Location = new System.Drawing.Point(140, 242);
            this.cboMaTG.Name = "cboMaTG";
            this.cboMaTG.Size = new System.Drawing.Size(210, 24);
            // 
            // btnMoTG
            // 
            this.btnMoTG.Location = new System.Drawing.Point(355, 241);
            this.btnMoTG.Name = "btnMoTG";
            this.btnMoTG.Size = new System.Drawing.Size(35, 26);
            this.btnMoTG.Text = "...";
            this.btnMoTG.UseVisualStyleBackColor = true;
            this.btnMoTG.Click += new System.EventHandler(this.btnMoTG_Click);
            // 
            // lblMaNXB
            // 
            this.lblMaNXB.AutoSize = true;
            this.lblMaNXB.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMaNXB.Location = new System.Drawing.Point(20, 280);
            this.lblMaNXB.Name = "lblMaNXB";
            this.lblMaNXB.Size = new System.Drawing.Size(74, 16);
            this.lblMaNXB.Text = "Mã nhà XB:";
            // 
            // cboMaNXB
            // 
            this.cboMaNXB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaNXB.Location = new System.Drawing.Point(140, 277);
            this.cboMaNXB.Name = "cboMaNXB";
            this.cboMaNXB.Size = new System.Drawing.Size(210, 24);
            // 
            // btnMoNXB
            // 
            this.btnMoNXB.Location = new System.Drawing.Point(355, 276);
            this.btnMoNXB.Name = "btnMoNXB";
            this.btnMoNXB.Size = new System.Drawing.Size(35, 26);
            this.btnMoNXB.Text = "...";
            this.btnMoNXB.UseVisualStyleBackColor = true;
            this.btnMoNXB.Click += new System.EventHandler(this.btnMoNXB_Click);
            // 
            // lblMaKho
            // 
            this.lblMaKho.AutoSize = true;
            this.lblMaKho.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMaKho.Location = new System.Drawing.Point(20, 315);
            this.lblMaKho.Name = "lblMaKho";
            this.lblMaKho.Size = new System.Drawing.Size(54, 16);
            this.lblMaKho.Text = "Mã kho:";
            // 
            // cboMaKho
            // 
            this.cboMaKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaKho.Location = new System.Drawing.Point(140, 312);
            this.cboMaKho.Name = "cboMaKho";
            this.cboMaKho.Size = new System.Drawing.Size(250, 24);
            // 
            // btnThem
            // 
            this.btnThem.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnThem.Location = new System.Drawing.Point(23, 350);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(85, 30);
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnSua.Location = new System.Drawing.Point(114, 350);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(85, 30);
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnXoa.Location = new System.Drawing.Point(205, 350);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(85, 30);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnHuy.Location = new System.Drawing.Point(296, 350);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(85, 30);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnLuu.Location = new System.Drawing.Point(114, 386);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(85, 30);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnThoat.Location = new System.Drawing.Point(205, 386);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(85, 30);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // dgvTaiLieu
            // 
            this.dgvTaiLieu.AllowUserToAddRows = false;
            this.dgvTaiLieu.AllowUserToDeleteRows = false;
            this.dgvTaiLieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTaiLieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTaiLieu.Location = new System.Drawing.Point(458, 18);
            this.dgvTaiLieu.MultiSelect = false;
            this.dgvTaiLieu.Name = "dgvTaiLieu";
            this.dgvTaiLieu.ReadOnly = true;
            this.dgvTaiLieu.RowHeadersWidth = 51;
            this.dgvTaiLieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiLieu.Size = new System.Drawing.Size(1023, 517);
            this.dgvTaiLieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTaiLieu_CellClick);
            // 
            // lblTongSo
            // 
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Location = new System.Drawing.Point(455, 551);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(111, 16);
            this.lblTongSo.Text = "Tổng số tài liệu: 0";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblMaSach);
            this.groupBox1.Controls.Add(this.txtMaSach);
            this.groupBox1.Controls.Add(this.lblTenSach);
            this.groupBox1.Controls.Add(this.txtTenSach);
            this.groupBox1.Controls.Add(this.lblNamXB);
            this.groupBox1.Controls.Add(this.txtNamXB);
            this.groupBox1.Controls.Add(this.lblGia);
            this.groupBox1.Controls.Add(this.txtGia);
            this.groupBox1.Controls.Add(this.lblSoLuong);
            this.groupBox1.Controls.Add(this.txtSoLuong);
            this.groupBox1.Controls.Add(this.lblMaTL);
            this.groupBox1.Controls.Add(this.cboMaTL);
            this.groupBox1.Controls.Add(this.btnMoTL);
            this.groupBox1.Controls.Add(this.lblMaTG);
            this.groupBox1.Controls.Add(this.cboMaTG);
            this.groupBox1.Controls.Add(this.btnMoTG);
            this.groupBox1.Controls.Add(this.lblMaNXB);
            this.groupBox1.Controls.Add(this.cboMaNXB);
            this.groupBox1.Controls.Add(this.btnMoNXB);
            this.groupBox1.Controls.Add(this.lblMaKho);
            this.groupBox1.Controls.Add(this.cboMaKho);
            this.groupBox1.Controls.Add(this.btnThem);
            this.groupBox1.Controls.Add(this.btnSua);
            this.groupBox1.Controls.Add(this.btnXoa);
            this.groupBox1.Controls.Add(this.btnHuy);
            this.groupBox1.Controls.Add(this.btnLuu);
            this.groupBox1.Controls.Add(this.btnThoat);
            this.groupBox1.Location = new System.Drawing.Point(20, 18);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(420, 430);
            this.groupBox1.TabStop = false;
            // 
            // Frm_TaiLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1493, 630);
            this.Controls.Add(this.lblTongSo);
            this.Controls.Add(this.dgvTaiLieu);
            this.Controls.Add(this.groupBox1);
            this.Name = "Frm_TaiLieu";
            this.Text = "Quản lý tài liệu";
            this.Load += new System.EventHandler(this.Frm_TaiLieu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiLieu)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMaSach;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.Label lblTenSach;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.Label lblNamXB;
        private System.Windows.Forms.TextBox txtNamXB;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblMaTL;
        private System.Windows.Forms.ComboBox cboMaTL;
        private System.Windows.Forms.Button btnMoTL; // MỚI
        private System.Windows.Forms.Label lblMaTG;
        private System.Windows.Forms.ComboBox cboMaTG;
        private System.Windows.Forms.Button btnMoTG; // MỚI
        private System.Windows.Forms.Label lblMaNXB;
        private System.Windows.Forms.ComboBox cboMaNXB;
        private System.Windows.Forms.Button btnMoNXB; // MỚI
        private System.Windows.Forms.Label lblMaKho;
        private System.Windows.Forms.ComboBox cboMaKho;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.DataGridView dgvTaiLieu;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}