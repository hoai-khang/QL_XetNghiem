using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmDangNhap
    {
        private Label lblTieuDe;
        private Label lblTen;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;

        private void InitializeComponent()
        {
            this.lblTieuDe = new Label();
            this.lblTen = new Label();
            this.txtTenDangNhap = new TextBox();
            this.lblMatKhau = new Label();
            this.txtMatKhau = new TextBox();
            this.chkHienMatKhau = new CheckBox();
            this.btnDangNhap = new Button();
            this.btnThoat = new Button();
            this.SuspendLayout();

            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new Point(32, 20);
            this.lblTieuDe.Size = new Size(350, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý xét nghiệm";

            this.lblTen.Name = "lblTen";
            this.lblTen.Location = new Point(32, 80);
            this.lblTen.Size = new Size(290, 22);
            this.lblTen.TabIndex = 1;
            this.lblTen.Text = "Tên đăng nhập";

            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Location = new Point(32, 104);
            this.txtTenDangNhap.Size = new Size(330, 28);
            this.txtTenDangNhap.TabIndex = 2;

            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Location = new Point(32, 148);
            this.lblMatKhau.Size = new Size(200, 22);
            this.lblMatKhau.TabIndex = 3;
            this.lblMatKhau.Text = "Mật khẩu";

            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Location = new Point(32, 172);
            this.txtMatKhau.Size = new Size(330, 28);
            this.txtMatKhau.TabIndex = 4;

            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Location = new Point(32, 209);
            this.chkHienMatKhau.Size = new Size(200, 28);
            this.chkHienMatKhau.TabIndex = 5;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";

            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Location = new Point(32, 260);
            this.btnDangNhap.Size = new Size(196, 40);
            this.btnDangNhap.TabIndex = 6;
            this.btnDangNhap.Text = "Đăng nhập";

            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Location = new Point(240, 260);
            this.btnThoat.Size = new Size(122, 40);
            this.btnThoat.TabIndex = 7;
            this.btnThoat.Text = "Thoát";
            this.lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = Color.Teal;
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.chkHienMatKhau.CheckedChanged += this.chkHienMatKhau_CheckedChanged;
            this.btnDangNhap.BackColor = Color.Teal;
            this.btnDangNhap.ForeColor = Color.White;
            this.btnDangNhap.FlatStyle = FlatStyle.Flat;
            this.btnDangNhap.Click += this.btnDangNhap_Click;
            this.btnThoat.DialogResult = DialogResult.Cancel;
            this.AcceptButton = this.btnDangNhap;
            this.CancelButton = this.btnThoat;
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(396, 326);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Đăng nhập | Quản lý xét nghiệm";
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.chkHienMatKhau);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.btnThoat);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
