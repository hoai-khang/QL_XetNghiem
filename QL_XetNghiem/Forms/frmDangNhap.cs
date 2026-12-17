using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                ThongBao("Vui lòng nhập tên đăng nhập.");
                txtTenDangNhap.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                ThongBao("Vui lòng nhập mật khẩu.");
                txtMatKhau.Focus();
                return;
            }

            try
            {
                bool biKhoa;
                var session = TaiKhoanDAL.DangNhap(txtTenDangNhap.Text.Trim(), txtMatKhau.Text, out biKhoa);
                if (session == null)
                {
                    ThongBao(biKhoa ? "Tài khoản hoặc nhân viên đã ngừng hoạt động."
                                    : "Tên đăng nhập hoặc mật khẩu không đúng.");
                    txtMatKhau.Focus();
                    txtMatKhau.SelectAll();
                    return;
                }
                UserSession.Current = session;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException ||
                                       ex is InvalidOperationException || ex is ArgumentException)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ThongBao("Không thể kết nối đến cơ sở dữ liệu. Vui lòng kiểm tra SQL Server.");
            }
        }

        private void ThongBao(string noiDung)
        {
            MessageBox.Show(this, noiDung, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
