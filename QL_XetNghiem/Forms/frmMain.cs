using System;
using System.Drawing;
using System.Windows.Forms;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmMain : Form
    {
        private Form currentPage;
        public bool IsLogoutRequested { get; private set; }

        public frmMain()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            var user = UserSession.Current;
            if (user == null)
            {
                Close();
                return;
            }

            lblTenNguoiDung.Text = user.HoTen;
            ApplyPermissions(user.VaiTro);
            ShowPage(btnTrangChu);
        }

        private void ApplyPermissions(string role)
        {
            bool admin = role == "Admin";
            bool reception = role == "TiepNhan";
            bool lab = role == "XetNghiem";
            lblVaiTro.Text = admin ? "Quản trị viên" : reception ? "Nhân viên tiếp nhận" :
                lab ? "Nhân viên xét nghiệm" : "Chưa cấp quyền";

            btnBenhNhan.Visible = btnPhieuXetNghiem.Visible = btnHoaDon.Visible = admin || reception;
            btnMauXetNghiem.Visible = btnKetQuaXetNghiem.Visible = admin || lab;
            btnNhanVien.Visible = btnLoaiXetNghiem.Visible = btnTaiKhoan.Visible = admin;
            btnTraCuu.Visible = btnThongKe.Visible = admin || reception || lab;
            foreach (Button button in pnlSidebar.Controls)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(12, 0, 0, 0);
            }
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            ShowPage((Button)sender);
        }

        private void ShowPage(Button selected)
        {
            lblTieuDeTrang.Text = selected.Text;
            foreach (Button button in pnlSidebar.Controls)
            {
                button.BackColor = button == selected ? Color.SteelBlue : pnlSidebar.BackColor;
                button.ForeColor = button == selected ? Color.White : Color.FromArgb(26, 60, 86);
            }

            if (selected == btnBenhNhan)
            {
                if (!(currentPage is frmBenhNhan))
                    OpenChildForm(new frmBenhNhan());
                return;
            }
            if (selected == btnNhanVien)
            {
                if (!(currentPage is frmNhanVien))
                    OpenChildForm(new frmNhanVien());
                return;
            }
            if (selected == btnLoaiXetNghiem)
            {
                if (!(currentPage is frmLoaiXetNghiem))
                    OpenChildForm(new frmLoaiXetNghiem());
                return;
            }
            if (selected == btnPhieuXetNghiem)
            {
                if (!(currentPage is frmPhieuXetNghiem))
                    OpenChildForm(new frmPhieuXetNghiem());
                return;
            }
            if (selected == btnMauXetNghiem)
            {
                if (!(currentPage is frmMauXetNghiem))
                    OpenChildForm(new frmMauXetNghiem());
                return;
            }
            if (selected == btnKetQuaXetNghiem)
            {
                if (!(currentPage is frmKetQuaXetNghiem))
                    OpenChildForm(new frmKetQuaXetNghiem());
                return;
            }
            if (selected == btnHoaDon)
            {
                if (!(currentPage is frmHoaDon))
                    OpenChildForm(new frmHoaDon());
                return;
            }
            if (selected == btnTaiKhoan)
            {
                if (!(currentPage is frmTaiKhoan))
                    OpenChildForm(new frmTaiKhoan());
                return;
            }
            if (selected == btnTraCuu)
            {
                if (!(currentPage is frmTraCuu))
                    OpenChildForm(new frmTraCuu());
                return;
            }
            if (selected == btnThongKe)
            {
                if (!(currentPage is frmThongKe))
                    OpenChildForm(new frmThongKe());
                return;
            }
            bool home = selected == btnTrangChu;
            var page = new Form { Text = selected.Text, BackColor = Color.White, Padding = new Padding(28) };
            var title = new Label
            {
                Text = home ? "QUẢN LÝ HOẠT ĐỘNG XÉT NGHIỆM Y TẾ TẠI PHÒNG KHÁM" : selected.Text,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 60, 86),
                Dock = DockStyle.Top,
                Height = 90
            };
            var description = new Label
            {
                Dock = DockStyle.Fill,
                Text = home ? "Xin chào, " + lblTenNguoiDung.Text + Environment.NewLine + lblVaiTro.Text +
                    Environment.NewLine + Environment.NewLine + "Chọn chức năng từ menu bên trái để bắt đầu."
                    : "Chức năng " + selected.Text + " sẽ được xây dựng ở giai đoạn sau."
            };
            page.Controls.Add(description);
            page.Controls.Add(title);
            OpenChildForm(page);
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentPage != null)
                currentPage.Dispose();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            currentPage = childForm;
            childForm.Show();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Bạn có chắc muốn đăng xuất không?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                IsLogoutRequested = true;
                Close();
            }
        }
    }
}
