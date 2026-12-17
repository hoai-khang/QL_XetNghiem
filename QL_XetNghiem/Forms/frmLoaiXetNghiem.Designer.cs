using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmLoaiXetNghiem
    {
        private TableLayoutPanel layout;
        private FlowLayoutPanel actions;
        private FlowLayoutPanel search;
        private TextBox txtTimKiem;
        private DataGridView dgvLoaiXetNghiem;
        private Label lblMaXN;
        private TextBox txtMaXN;
        private Label lblTenXN;
        private TextBox txtTenXN;
        private Label lblNhomXN;
        private ComboBox cboNhomXN;
        private Label lblLoaiMau;
        private ComboBox cboLoaiMau;
        private Label lblDonViTinh;
        private TextBox txtDonViTinh;
        private Label lblGiaTriThamChieu;
        private TextBox txtGiaTriThamChieu;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Label lblThoiGianDuKien;
        private TextBox txtThoiGianDuKien;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnLamMoi;
        private Button btnTimKiem;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaXN = new System.Windows.Forms.Label();
            this.txtMaXN = new System.Windows.Forms.TextBox();
            this.lblTenXN = new System.Windows.Forms.Label();
            this.txtTenXN = new System.Windows.Forms.TextBox();
            this.lblNhomXN = new System.Windows.Forms.Label();
            this.cboNhomXN = new System.Windows.Forms.ComboBox();
            this.lblLoaiMau = new System.Windows.Forms.Label();
            this.cboLoaiMau = new System.Windows.Forms.ComboBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.txtDonViTinh = new System.Windows.Forms.TextBox();
            this.lblGiaTriThamChieu = new System.Windows.Forms.Label();
            this.txtGiaTriThamChieu = new System.Windows.Forms.TextBox();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lblThoiGianDuKien = new System.Windows.Forms.Label();
            this.txtThoiGianDuKien = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.FlowLayoutPanel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvLoaiXetNghiem = new System.Windows.Forms.DataGridView();
            this.layout.SuspendLayout();
            this.actions.SuspendLayout();
            this.search.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiXetNghiem)).BeginInit();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 4;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layout.Controls.Add(this.lblMaXN, 0, 0);
            this.layout.Controls.Add(this.txtMaXN, 1, 0);
            this.layout.Controls.Add(this.lblTenXN, 2, 0);
            this.layout.Controls.Add(this.txtTenXN, 3, 0);
            this.layout.Controls.Add(this.lblNhomXN, 0, 1);
            this.layout.Controls.Add(this.cboNhomXN, 1, 1);
            this.layout.Controls.Add(this.lblLoaiMau, 2, 1);
            this.layout.Controls.Add(this.cboLoaiMau, 3, 1);
            this.layout.Controls.Add(this.lblDonViTinh, 0, 2);
            this.layout.Controls.Add(this.txtDonViTinh, 1, 2);
            this.layout.Controls.Add(this.lblGiaTriThamChieu, 2, 2);
            this.layout.Controls.Add(this.txtGiaTriThamChieu, 3, 2);
            this.layout.Controls.Add(this.lblDonGia, 0, 3);
            this.layout.Controls.Add(this.txtDonGia, 1, 3);
            this.layout.Controls.Add(this.lblThoiGianDuKien, 2, 3);
            this.layout.Controls.Add(this.txtThoiGianDuKien, 3, 3);
            this.layout.Controls.Add(this.lblTrangThai, 0, 4);
            this.layout.Controls.Add(this.cboTrangThai, 1, 4);
            this.layout.Controls.Add(this.actions, 0, 5);
            this.layout.Controls.Add(this.search, 0, 6);
            this.layout.Controls.Add(this.dgvLoaiXetNghiem, 0, 7);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(10);
            this.layout.RowCount = 8;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Size = new System.Drawing.Size(780, 540);
            this.layout.TabIndex = 0;
            // 
            // lblMaXN
            // 
            this.lblMaXN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaXN.Location = new System.Drawing.Point(13, 10);
            this.lblMaXN.Name = "lblMaXN";
            this.lblMaXN.Size = new System.Drawing.Size(100, 34);
            this.lblMaXN.TabIndex = 0;
            this.lblMaXN.Text = "Mã XN";
            this.lblMaXN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMaXN
            // 
            this.txtMaXN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaXN.Location = new System.Drawing.Point(119, 13);
            this.txtMaXN.Name = "txtMaXN";
            this.txtMaXN.ReadOnly = true;
            this.txtMaXN.Size = new System.Drawing.Size(267, 25);
            this.txtMaXN.TabIndex = 1;
            // 
            // lblTenXN
            // 
            this.lblTenXN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenXN.Location = new System.Drawing.Point(392, 10);
            this.lblTenXN.Name = "lblTenXN";
            this.lblTenXN.Size = new System.Drawing.Size(102, 34);
            this.lblTenXN.TabIndex = 2;
            this.lblTenXN.Text = "Tên xét nghiệm";
            this.lblTenXN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTenXN
            // 
            this.txtTenXN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenXN.Location = new System.Drawing.Point(500, 13);
            this.txtTenXN.MaxLength = 120;
            this.txtTenXN.Name = "txtTenXN";
            this.txtTenXN.Size = new System.Drawing.Size(267, 25);
            this.txtTenXN.TabIndex = 3;
            // 
            // lblNhomXN
            // 
            this.lblNhomXN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNhomXN.Location = new System.Drawing.Point(13, 44);
            this.lblNhomXN.Name = "lblNhomXN";
            this.lblNhomXN.Size = new System.Drawing.Size(100, 34);
            this.lblNhomXN.TabIndex = 4;
            this.lblNhomXN.Text = "Nhóm xét nghiệm";
            this.lblNhomXN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboNhomXN
            // 
            this.cboNhomXN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNhomXN.Location = new System.Drawing.Point(119, 47);
            this.cboNhomXN.MaxLength = 60;
            this.cboNhomXN.Name = "cboNhomXN";
            this.cboNhomXN.Size = new System.Drawing.Size(267, 25);
            this.cboNhomXN.TabIndex = 5;
            // 
            // lblLoaiMau
            // 
            this.lblLoaiMau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoaiMau.Location = new System.Drawing.Point(392, 44);
            this.lblLoaiMau.Name = "lblLoaiMau";
            this.lblLoaiMau.Size = new System.Drawing.Size(102, 34);
            this.lblLoaiMau.TabIndex = 6;
            this.lblLoaiMau.Text = "Loại mẫu";
            this.lblLoaiMau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboLoaiMau
            // 
            this.cboLoaiMau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLoaiMau.Location = new System.Drawing.Point(500, 47);
            this.cboLoaiMau.MaxLength = 60;
            this.cboLoaiMau.Name = "cboLoaiMau";
            this.cboLoaiMau.Size = new System.Drawing.Size(267, 25);
            this.cboLoaiMau.TabIndex = 7;
            // 
            // lblDonViTinh
            // 
            this.lblDonViTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDonViTinh.Location = new System.Drawing.Point(13, 78);
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.Size = new System.Drawing.Size(100, 34);
            this.lblDonViTinh.TabIndex = 8;
            this.lblDonViTinh.Text = "Đơn vị tính";
            this.lblDonViTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDonViTinh
            // 
            this.txtDonViTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDonViTinh.Location = new System.Drawing.Point(119, 81);
            this.txtDonViTinh.MaxLength = 30;
            this.txtDonViTinh.Name = "txtDonViTinh";
            this.txtDonViTinh.Size = new System.Drawing.Size(267, 25);
            this.txtDonViTinh.TabIndex = 9;
            // 
            // lblGiaTriThamChieu
            // 
            this.lblGiaTriThamChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGiaTriThamChieu.Location = new System.Drawing.Point(392, 78);
            this.lblGiaTriThamChieu.Name = "lblGiaTriThamChieu";
            this.lblGiaTriThamChieu.Size = new System.Drawing.Size(102, 34);
            this.lblGiaTriThamChieu.TabIndex = 10;
            this.lblGiaTriThamChieu.Text = "Giá trị tham chiếu";
            this.lblGiaTriThamChieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtGiaTriThamChieu
            // 
            this.txtGiaTriThamChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGiaTriThamChieu.Location = new System.Drawing.Point(500, 81);
            this.txtGiaTriThamChieu.MaxLength = 100;
            this.txtGiaTriThamChieu.Name = "txtGiaTriThamChieu";
            this.txtGiaTriThamChieu.Size = new System.Drawing.Size(267, 25);
            this.txtGiaTriThamChieu.TabIndex = 11;
            // 
            // lblDonGia
            // 
            this.lblDonGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDonGia.Location = new System.Drawing.Point(13, 112);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(100, 34);
            this.lblDonGia.TabIndex = 12;
            this.lblDonGia.Text = "Đơn giá";
            this.lblDonGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDonGia
            // 
            this.txtDonGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDonGia.Location = new System.Drawing.Point(119, 115);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(267, 25);
            this.txtDonGia.TabIndex = 13;
            // 
            // lblThoiGianDuKien
            // 
            this.lblThoiGianDuKien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThoiGianDuKien.Location = new System.Drawing.Point(392, 112);
            this.lblThoiGianDuKien.Name = "lblThoiGianDuKien";
            this.lblThoiGianDuKien.Size = new System.Drawing.Size(102, 34);
            this.lblThoiGianDuKien.TabIndex = 14;
            this.lblThoiGianDuKien.Text = "Thời gian (phút)";
            this.lblThoiGianDuKien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtThoiGianDuKien
            // 
            this.txtThoiGianDuKien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtThoiGianDuKien.Location = new System.Drawing.Point(500, 115);
            this.txtThoiGianDuKien.Name = "txtThoiGianDuKien";
            this.txtThoiGianDuKien.Size = new System.Drawing.Size(267, 25);
            this.txtThoiGianDuKien.TabIndex = 15;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrangThai.Location = new System.Drawing.Point(13, 146);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(100, 34);
            this.lblTrangThai.TabIndex = 16;
            this.lblTrangThai.Text = "Trạng thái";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Hoạt động",
            "Ngừng hoạt động"});
            this.cboTrangThai.Location = new System.Drawing.Point(119, 149);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(267, 25);
            this.cboTrangThai.TabIndex = 17;
            // 
            // actions
            // 
            this.layout.SetColumnSpan(this.actions, 4);
            this.actions.Controls.Add(this.btnThem);
            this.actions.Controls.Add(this.btnSua);
            this.actions.Controls.Add(this.btnXoa);
            this.actions.Controls.Add(this.btnLuu);
            this.actions.Controls.Add(this.btnHuy);
            this.actions.Controls.Add(this.btnLamMoi);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(13, 183);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(754, 34);
            this.actions.TabIndex = 18;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(3, 3);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(70, 28);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(79, 3);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(70, 28);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "Sửa";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(155, 3);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(70, 28);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa";
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(231, 3);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(70, 28);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(307, 3);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(70, 28);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(383, 3);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(70, 28);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            // 
            // search
            // 
            this.layout.SetColumnSpan(this.search, 4);
            this.search.Controls.Add(this.txtTimKiem);
            this.search.Controls.Add(this.btnTimKiem);
            this.search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.search.Location = new System.Drawing.Point(13, 223);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(754, 36);
            this.search.TabIndex = 19;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.AccessibleName = "Từ khóa tìm loại xét nghiệm";
            this.txtTimKiem.Location = new System.Drawing.Point(3, 3);
            this.txtTimKiem.MaxLength = 120;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(210, 25);
            this.txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(219, 3);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(70, 28);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm kiếm";
            // 
            // dgvLoaiXetNghiem
            // 
            this.dgvLoaiXetNghiem.AllowUserToAddRows = false;
            this.dgvLoaiXetNghiem.AllowUserToDeleteRows = false;
            this.dgvLoaiXetNghiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvLoaiXetNghiem.BackgroundColor = System.Drawing.Color.White;
            this.layout.SetColumnSpan(this.dgvLoaiXetNghiem, 4);
            this.dgvLoaiXetNghiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoaiXetNghiem.Location = new System.Drawing.Point(13, 265);
            this.dgvLoaiXetNghiem.MultiSelect = false;
            this.dgvLoaiXetNghiem.Name = "dgvLoaiXetNghiem";
            this.dgvLoaiXetNghiem.ReadOnly = true;
            this.dgvLoaiXetNghiem.RowHeadersVisible = false;
            this.dgvLoaiXetNghiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiXetNghiem.Size = new System.Drawing.Size(754, 262);
            this.dgvLoaiXetNghiem.TabIndex = 20;
            // 
            // frmLoaiXetNghiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(60)))), ((int)(((byte)(86)))));
            this.Name = "frmLoaiXetNghiem";
            this.Text = "Loại xét nghiệm";
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.actions.ResumeLayout(false);
            this.search.ResumeLayout(false);
            this.search.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiXetNghiem)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
