using System.Windows.Forms;
using System.Drawing;

namespace Forms_QuanLyThuVien
{
    partial class Frm_NhanVien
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
            this.pnlThongTinNV = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnHuyNV = new System.Windows.Forms.Button();
            this.btnXoaNV = new System.Windows.Forms.Button();
            this.btnSuaNV = new System.Windows.Forms.Button();
            this.btnLuuNV = new System.Windows.Forms.Button();
            this.btnThemNV = new System.Windows.Forms.Button();
            this.txtLuongNV = new System.Windows.Forms.TextBox();
            this.dtNgayVaoNV = new System.Windows.Forms.DateTimePicker();
            // ĐÃ THAY ĐỔI: Thay thế txtChucVuNV bằng cboChucVuNV
            this.cboChucVuNV = new System.Windows.Forms.ComboBox();
            this.cboPhaiNV = new System.Windows.Forms.ComboBox();
            this.txtHoTenNV = new System.Windows.Forms.TextBox();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.lblLuongNV = new System.Windows.Forms.Label();
            this.lblNgayVaoNV = new System.Windows.Forms.Label();
            this.lblChucVuNV = new System.Windows.Forms.Label();
            this.lblPhaiNV = new System.Windows.Forms.Label();
            this.lblHoTenNV = new System.Windows.Forms.Label();
            this.lblMaNV = new System.Windows.Forms.Label();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.lblTongSoNV = new System.Windows.Forms.Label();
            this.pnlThongTinNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlThongTinNV
            // 
            this.pnlThongTinNV.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                                        | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlThongTinNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongTinNV.BackColor = System.Drawing.Color.White;
            this.pnlThongTinNV.Controls.Add(this.btnThoat);
            this.pnlThongTinNV.Controls.Add(this.btnHuyNV);
            this.pnlThongTinNV.Controls.Add(this.btnXoaNV);
            this.pnlThongTinNV.Controls.Add(this.btnSuaNV);
            this.pnlThongTinNV.Controls.Add(this.btnLuuNV);
            this.pnlThongTinNV.Controls.Add(this.btnThemNV);
            this.pnlThongTinNV.Controls.Add(this.txtLuongNV);
            this.pnlThongTinNV.Controls.Add(this.dtNgayVaoNV);
            this.pnlThongTinNV.Controls.Add(this.cboChucVuNV); // ĐÃ THAY ĐỔI
            this.pnlThongTinNV.Controls.Add(this.cboPhaiNV);
            this.pnlThongTinNV.Controls.Add(this.txtHoTenNV);
            this.pnlThongTinNV.Controls.Add(this.txtMaNV);
            this.pnlThongTinNV.Controls.Add(this.lblLuongNV);
            this.pnlThongTinNV.Controls.Add(this.lblNgayVaoNV);
            this.pnlThongTinNV.Controls.Add(this.lblChucVuNV);
            this.pnlThongTinNV.Controls.Add(this.lblPhaiNV);
            this.pnlThongTinNV.Controls.Add(this.lblHoTenNV);
            this.pnlThongTinNV.Controls.Add(this.lblMaNV);
            this.pnlThongTinNV.Location = new System.Drawing.Point(12, 12);
            this.pnlThongTinNV.Name = "pnlThongTinNV";
            this.pnlThongTinNV.Size = new System.Drawing.Size(430, 430);
            this.pnlThongTinNV.TabIndex = 0;
            // 
            // btnThoat
            // 
            this.btnThoat.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnThoat.Location = new System.Drawing.Point(230, 285);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(80, 31);
            this.btnThoat.TabIndex = 11;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnHuyNV
            // 
            this.btnHuyNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnHuyNV.Location = new System.Drawing.Point(30, 285);
            this.btnHuyNV.Name = "btnHuyNV";
            this.btnHuyNV.Size = new System.Drawing.Size(80, 31);
            this.btnHuyNV.TabIndex = 9;
            this.btnHuyNV.Text = "Hủy";
            this.btnHuyNV.UseVisualStyleBackColor = true;
            this.btnHuyNV.Click += new System.EventHandler(this.btnHuyNV_Click);
            // 
            // btnXoaNV
            // 
            this.btnXoaNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnXoaNV.Location = new System.Drawing.Point(230, 245);
            this.btnXoaNV.Name = "btnXoaNV";
            this.btnXoaNV.Size = new System.Drawing.Size(80, 31);
            this.btnXoaNV.TabIndex = 8;
            this.btnXoaNV.Text = "Xóa";
            this.btnXoaNV.UseVisualStyleBackColor = true;
            this.btnXoaNV.Click += new System.EventHandler(this.btnXoaNV_Click);
            // 
            // btnSuaNV
            // 
            this.btnSuaNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnSuaNV.Location = new System.Drawing.Point(130, 245);
            this.btnSuaNV.Name = "btnSuaNV";
            this.btnSuaNV.Size = new System.Drawing.Size(80, 31);
            this.btnSuaNV.TabIndex = 7;
            this.btnSuaNV.Text = "Sửa";
            this.btnSuaNV.UseVisualStyleBackColor = true;
            this.btnSuaNV.Click += new System.EventHandler(this.btnSuaNV_Click);
            // 
            // btnLuuNV
            // 
            this.btnLuuNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnLuuNV.Location = new System.Drawing.Point(130, 285);
            this.btnLuuNV.Name = "btnLuuNV";
            this.btnLuuNV.Size = new System.Drawing.Size(80, 31);
            this.btnLuuNV.TabIndex = 10;
            this.btnLuuNV.Text = "Lưu";
            this.btnLuuNV.UseVisualStyleBackColor = true;
            this.btnLuuNV.Click += new System.EventHandler(this.btnLuuNV_Click);
            // 
            // btnThemNV
            // 
            this.btnThemNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnThemNV.Location = new System.Drawing.Point(30, 245);
            this.btnThemNV.Name = "btnThemNV";
            this.btnThemNV.Size = new System.Drawing.Size(80, 31);
            this.btnThemNV.TabIndex = 6;
            this.btnThemNV.Text = "Thêm";
            this.btnThemNV.UseVisualStyleBackColor = true;
            this.btnThemNV.Click += new System.EventHandler(this.btnThemNV_Click);
            // 
            // txtLuongNV
            // 
            this.txtLuongNV.Location = new System.Drawing.Point(130, 200);
            this.txtLuongNV.Name = "txtLuongNV";
            this.txtLuongNV.Size = new System.Drawing.Size(250, 22);
            this.txtLuongNV.TabIndex = 5;
            // 
            // dtNgayVaoNV
            // 
            this.dtNgayVaoNV.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNgayVaoNV.Location = new System.Drawing.Point(130, 165);
            this.dtNgayVaoNV.Name = "dtNgayVaoNV";
            this.dtNgayVaoNV.Size = new System.Drawing.Size(250, 22);
            this.dtNgayVaoNV.TabIndex = 4;
            // 
            // cboChucVuNV (ĐÃ THAY ĐỔI TỪ txtChucVuNV)
            // 
            this.cboChucVuNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChucVuNV.FormattingEnabled = true;
            this.cboChucVuNV.Location = new System.Drawing.Point(130, 130);
            this.cboChucVuNV.Name = "cboChucVuNV";
            this.cboChucVuNV.Size = new System.Drawing.Size(250, 24);
            this.cboChucVuNV.TabIndex = 3;
            this.cboChucVuNV.SelectedIndexChanged += new System.EventHandler(this.cboChucVuNV_SelectedIndexChanged); // GÁN SỰ KIỆN MỚI
            // 
            // cboPhaiNV
            // 
            this.cboPhaiNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhaiNV.FormattingEnabled = true;
            this.cboPhaiNV.Location = new System.Drawing.Point(130, 95);
            this.cboPhaiNV.Name = "cboPhaiNV";
            this.cboPhaiNV.Size = new System.Drawing.Size(250, 24);
            this.cboPhaiNV.TabIndex = 2;
            // 
            // txtHoTenNV
            // 
            this.txtHoTenNV.Location = new System.Drawing.Point(130, 60);
            this.txtHoTenNV.Name = "txtHoTenNV";
            this.txtHoTenNV.Size = new System.Drawing.Size(250, 22);
            this.txtHoTenNV.TabIndex = 1;
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(130, 25);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.Size = new System.Drawing.Size(250, 22);
            this.txtMaNV.TabIndex = 0;
            // 
            // lblLuongNV
            // 
            this.lblLuongNV.AutoSize = true;
            this.lblLuongNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblLuongNV.Location = new System.Drawing.Point(20, 203);
            this.lblLuongNV.Name = "lblLuongNV";
            this.lblLuongNV.Size = new System.Drawing.Size(47, 16);
            this.lblLuongNV.TabIndex = 0;
            this.lblLuongNV.Text = "Lương:";
            // 
            // lblNgayVaoNV
            // 
            this.lblNgayVaoNV.AutoSize = true;
            this.lblNgayVaoNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblNgayVaoNV.Location = new System.Drawing.Point(20, 168);
            this.lblNgayVaoNV.Name = "lblNgayVaoNV";
            this.lblNgayVaoNV.Size = new System.Drawing.Size(94, 16);
            this.lblNgayVaoNV.TabIndex = 0;
            this.lblNgayVaoNV.Text = "Ngày vào làm:";
            // 
            // lblChucVuNV
            // 
            this.lblChucVuNV.AutoSize = true;
            this.lblChucVuNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblChucVuNV.Location = new System.Drawing.Point(20, 133);
            this.lblChucVuNV.Name = "lblChucVuNV";
            this.lblChucVuNV.Size = new System.Drawing.Size(57, 16);
            this.lblChucVuNV.TabIndex = 0;
            this.lblChucVuNV.Text = "Chức vụ:";
            // 
            // lblPhaiNV
            // 
            this.lblPhaiNV.AutoSize = true;
            this.lblPhaiNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblPhaiNV.Location = new System.Drawing.Point(20, 98);
            this.lblPhaiNV.Name = "lblPhaiNV";
            this.lblPhaiNV.Size = new System.Drawing.Size(37, 16);
            this.lblPhaiNV.TabIndex = 0;
            this.lblPhaiNV.Text = "Phái:";
            // 
            // lblHoTenNV
            // 
            this.lblHoTenNV.AutoSize = true;
            this.lblHoTenNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblHoTenNV.Location = new System.Drawing.Point(20, 63);
            this.lblHoTenNV.Name = "lblHoTenNV";
            this.lblHoTenNV.Size = new System.Drawing.Size(49, 16);
            this.lblHoTenNV.TabIndex = 0;
            this.lblHoTenNV.Text = "Họ tên:";
            // 
            // lblMaNV
            // 
            this.lblMaNV.AutoSize = true;
            this.lblMaNV.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMaNV.Location = new System.Drawing.Point(20, 28);
            this.lblMaNV.Name = "lblMaNV";
            this.lblMaNV.Size = new System.Drawing.Size(89, 16);
            this.lblMaNV.TabIndex = 0;
            this.lblMaNV.Text = "Mã nhân viên:";
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                                        | System.Windows.Forms.AnchorStyles.Left)
                                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Location = new System.Drawing.Point(448, 12);
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersWidth = 51;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(820, 410);
            this.dgvNhanVien.TabIndex = 1;
            this.dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);
            // 
            // lblTongSoNV
            // 
            this.lblTongSoNV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongSoNV.AutoSize = true;
            this.lblTongSoNV.Location = new System.Drawing.Point(445, 430);
            this.lblTongSoNV.Name = "lblTongSoNV";
            this.lblTongSoNV.Size = new System.Drawing.Size(130, 16);
            this.lblTongSoNV.TabIndex = 2;
            this.lblTongSoNV.Text = "Tổng số nhân viên: 0";
            // 
            // Frm_NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(1280, 460);
            this.Controls.Add(this.lblTongSoNV);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.pnlThongTinNV);
            this.Name = "Frm_NhanVien";
            this.Text = "Quản lý nhân viên";
            this.Load += new System.EventHandler(this.Frm_NhanVien_Load);
            this.pnlThongTinNV.ResumeLayout(false);
            this.pnlThongTinNV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlThongTinNV;
        private System.Windows.Forms.Label lblMaNV;
        private System.Windows.Forms.Label lblHoTenNV;
        private System.Windows.Forms.Label lblPhaiNV;
        private System.Windows.Forms.Label lblChucVuNV;
        private System.Windows.Forms.Label lblNgayVaoNV;
        private System.Windows.Forms.Label lblLuongNV;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.TextBox txtHoTenNV;
        private System.Windows.Forms.ComboBox cboPhaiNV;
        private System.Windows.Forms.ComboBox cboChucVuNV; // ĐÃ THAY ĐỔI
        private System.Windows.Forms.DateTimePicker dtNgayVaoNV;
        private System.Windows.Forms.TextBox txtLuongNV;
        private System.Windows.Forms.Button btnThemNV;
        private System.Windows.Forms.Button btnLuuNV;
        private System.Windows.Forms.Button btnSuaNV;
        private System.Windows.Forms.Button btnXoaNV;
        private System.Windows.Forms.Button btnHuyNV;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Label lblTongSoNV;
    }
}