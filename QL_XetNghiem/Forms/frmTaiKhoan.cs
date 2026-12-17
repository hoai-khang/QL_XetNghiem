using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmTaiKhoan : Form
    {
        private enum Mode { Browse, Create, Edit, ResetPassword }
        private Mode mode;
        private TaiKhoan before;
        private bool loading;

        public frmTaiKhoan()
        {
            InitializeComponent();
            tabs.Selecting += (s, e) => { if (mode != Mode.Browse && e.TabPage == tabList) e.Cancel = true; };
            btnCreate.Click += (s, e) => Run(BeginCreate);
            btnEdit.Click += (s, e) => Run(BeginEdit);
            btnResetPwd.Click += (s, e) => Run(BeginResetPassword);
            btnSave.Click += (s, e) => Run(Save);
            btnCancel.Click += (s, e) => Run(() => { SetMode(Mode.Browse); SelectAccount(); });
            btnRefresh.Click += (s, e) => Run(() => { txtKeyword.Clear(); Reload(); });
            btnFind.Click += (s, e) => Run(() => Reload());
            dgvAccounts.CurrentCellChanged += (s, e) => { if (!loading && mode == Mode.Browse) Run(SelectAccount); };
            dgvAccounts.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) tabs.SelectedTab = tabDetail; };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            var user = UserSession.Current;
            if (user == null || user.VaiTro != "Admin")
            {
                Close();
                return;
            }
            cboRole.Items.Clear();
            cboRole.Items.AddRange(TaiKhoanDAL.ValidRoles);
            cboStatus.Items.Clear();
            cboStatus.Items.Add("Hoạt động");
            cboStatus.Items.Add("Đã khóa");
            SetMode(Mode.Browse);
            Run(() => Reload());
        }

        private void SetMode(Mode next)
        {
            mode = next;
            bool browsing = next == Mode.Browse;
            bool creating = next == Mode.Create;
            bool editing = next == Mode.Edit;
            bool resetting = next == Mode.ResetPassword;

            tabList.Enabled = btnCreate.Enabled = btnRefresh.Enabled = browsing;
            btnEdit.Enabled = btnResetPwd.Enabled = browsing && before != null;
            btnSave.Enabled = btnCancel.Enabled = !browsing;

            txtUsername.ReadOnly = !creating;
            cboEmployee.Enabled = creating;
            cboRole.Enabled = creating || editing;
            cboStatus.Enabled = creating || editing;
            txtPassword.ReadOnly = !(creating || resetting);
            txtConfirm.ReadOnly = !(creating || resetting);

            if (!creating && !resetting)
            {
                txtPassword.Clear();
                txtConfirm.Clear();
            }
        }

        private void Reload(string selectCode = null)
        {
            loading = true;
            try
            {
                var table = TaiKhoanDAL.Search(txtKeyword.Text);
                dgvAccounts.DataSource = table;
                string[] hidden = { "TrangThai", "NhanVienHoatDong" };
                foreach (string name in hidden)
                    if (dgvAccounts.Columns.Contains(name)) dgvAccounts.Columns[name].Visible = false;

                string[] fields = { "MaTK", "TenDangNhap", "MaNV", "TenNhanVien", "ChucVu", "VaiTro", "TenTrangThai" };
                string[] titles = { "Mã TK", "Tên đăng nhập", "Mã NV", "Họ tên nhân viên", "Chức vụ", "Vai trò", "Trạng thái" };
                for (int i = 0; i < fields.Length; i++)
                {
                    if (dgvAccounts.Columns.Contains(fields[i]))
                    {
                        dgvAccounts.Columns[fields[i]].HeaderText = titles[i];
                        dgvAccounts.Columns[fields[i]].DisplayIndex = i;
                    }
                }

                if (selectCode != null)
                {
                    foreach (DataGridViewRow row in dgvAccounts.Rows)
                    {
                        if (Equals(row.Cells["MaTK"].Value, selectCode))
                        {
                            dgvAccounts.CurrentCell = row.Cells["MaTK"];
                            break;
                        }
                    }
                }
            }
            finally
            {
                loading = false;
            }
            SelectAccount();
        }

        private void SelectAccount()
        {
            before = null;
            txtCode.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirm.Clear();
            cboEmployee.DataSource = null;
            cboRole.SelectedIndex = -1;
            cboStatus.SelectedIndex = -1;

            var r = dgvAccounts.CurrentRow == null ? null : dgvAccounts.CurrentRow.DataBoundItem as DataRowView;
            if (r == null)
            {
                btnEdit.Enabled = btnResetPwd.Enabled = false;
                return;
            }

            string maTK = Convert.ToString(r["MaTK"]);
            string username = Convert.ToString(r["TenDangNhap"]);
            string maNV = Convert.ToString(r["MaNV"]);
            string tenNV = Convert.ToString(r["TenNhanVien"]);
            string chucVu = Convert.ToString(r["ChucVu"]);
            string role = Convert.ToString(r["VaiTro"]);
            bool active = Convert.ToBoolean(r["TrangThai"]);

            txtCode.Text = maTK;
            txtUsername.Text = username;

            loading = true;
            try
            {
                var empTable = new DataTable();
                empTable.Columns.Add("MaNV", typeof(string));
                empTable.Columns.Add("HienThi", typeof(string));
                empTable.Rows.Add(maNV, maNV + " - " + tenNV + " (" + chucVu + ")");
                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = empTable;
                cboEmployee.SelectedIndex = 0;

                cboRole.SelectedItem = role;
                cboStatus.SelectedIndex = active ? 0 : 1;
            }
            finally
            {
                loading = false;
            }

            before = new TaiKhoan
            {
                MaTK = maTK,
                TenDangNhap = username,
                MaNV = maNV,
                VaiTro = role,
                TrangThai = active
            };
            btnEdit.Enabled = btnResetPwd.Enabled = mode == Mode.Browse;
        }

        private void BeginCreate()
        {
            var employees = TaiKhoanDAL.EmployeesWithoutAccount();
            if (employees.Rows.Count == 0)
                throw new InvalidOperationException("Hiện không có nhân viên đang hoạt động nào chưa có tài khoản.");

            loading = true;
            try
            {
                before = null;
                txtCode.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();
                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = employees;
                cboEmployee.SelectedIndex = 0;
                cboRole.SelectedItem = "TiepNhan";
                cboStatus.SelectedIndex = 0;
            }
            finally
            {
                loading = false;
            }

            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Create);
            txtUsername.Focus();
        }

        private void BeginEdit()
        {
            if (before == null)
                throw new InvalidOperationException("Vui lòng chọn tài khoản cần sửa.");
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Edit);
            cboRole.Focus();
        }

        private void BeginResetPassword()
        {
            if (before == null)
                throw new InvalidOperationException("Vui lòng chọn tài khoản cần đặt lại mật khẩu.");
            txtPassword.Clear();
            txtConfirm.Clear();
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.ResetPassword);
            txtPassword.Focus();
        }

        private void CheckPasswordMatch()
        {
            if (txtPassword.Text != txtConfirm.Text)
                throw new InvalidOperationException("Mật khẩu xác nhận không khớp.");
        }

        private void Save()
        {
            if (mode == Mode.Create)
            {
                CheckPasswordMatch();
                var account = new TaiKhoan
                {
                    TenDangNhap = txtUsername.Text.Trim(),
                    MaNV = cboEmployee.SelectedValue as string,
                    VaiTro = cboRole.SelectedItem as string,
                    TrangThai = cboStatus.SelectedIndex == 0
                };
                string maTK = TaiKhoanDAL.Create(account, txtPassword.Text);
                txtPassword.Clear();
                txtConfirm.Clear();
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(maTK);
                MessageBox.Show(this, "Đã tạo tài khoản " + maTK + ".", "Quản lý tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mode == Mode.Edit)
            {
                var account = new TaiKhoan
                {
                    MaTK = before.MaTK,
                    TenDangNhap = before.TenDangNhap,
                    MaNV = before.MaNV,
                    VaiTro = cboRole.SelectedItem as string,
                    TrangThai = cboStatus.SelectedIndex == 0
                };
                TaiKhoanDAL.Update(account, before);
                string maTK = before.MaTK;
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(maTK);
                MessageBox.Show(this, "Đã cập nhật tài khoản " + maTK + "." + Environment.NewLine +
                    "Thay đổi vai trò/trạng thái có hiệu lực từ lần đăng nhập tiếp theo.",
                    "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mode == Mode.ResetPassword)
            {
                CheckPasswordMatch();
                string maTK = before.MaTK;
                TaiKhoanDAL.ResetPassword(maTK, txtPassword.Text);
                txtPassword.Clear();
                txtConfirm.Clear();
                SetMode(Mode.Browse);
                Reload(maTK);
                MessageBox.Show(this, "Đã đặt lại mật khẩu cho tài khoản " + maTK + "." + Environment.NewLine +
                    "Mật khẩu mới có hiệu lực từ lần đăng nhập tiếp theo.",
                    "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Run(Action work)
        {
            try { work(); }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                string message;
                switch (ex.Number)
                {
                    case 2627:
                    case 2601: message = "Tên đăng nhập hoặc nhân viên đã có tài khoản."; break;
                    case 547: message = "Dữ liệu tài khoản không hợp lệ hoặc vi phạm ràng buộc vai trò."; break;
                    default: message = "Không thể hoàn tất thao tác. Vui lòng kiểm tra kết nối SQL Server và tải lại danh sách."; break;
                }
                MessageBox.Show(this, message, "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể hoàn tất thao tác. Vui lòng kiểm tra cấu hình và dữ liệu.",
                    "Quản lý tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
