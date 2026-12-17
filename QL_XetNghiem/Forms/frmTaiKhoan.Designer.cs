using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmTaiKhoan
    {
        private FlowLayoutPanel toolbar;
        private Button btnCreate;
        private Button btnEdit;
        private Button btnResetPwd;
        private Button btnSave;
        private Button btnCancel;
        private Button btnRefresh;
        private TabControl tabs;
        private TabPage tabList;
        private TabPage tabDetail;
        private FlowLayoutPanel searchPanel;
        private TextBox txtKeyword;
        private Button btnFind;
        private DataGridView dgvAccounts;
        private TableLayoutPanel header;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblRole;
        private ComboBox cboRole;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblNotice;

        private void InitializeComponent()
        {
            this.toolbar = new FlowLayoutPanel();
            this.btnCreate = new Button();
            this.btnEdit = new Button();
            this.btnResetPwd = new Button();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.btnRefresh = new Button();
            this.tabs = new TabControl();
            this.tabList = new TabPage();
            this.tabDetail = new TabPage();
            this.searchPanel = new FlowLayoutPanel();
            this.txtKeyword = new TextBox();
            this.btnFind = new Button();
            this.dgvAccounts = new DataGridView();
            this.header = new TableLayoutPanel();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblRole = new Label();
            this.cboRole = new ComboBox();
            this.lblStatus = new Label();
            this.cboStatus = new ComboBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblConfirm = new Label();
            this.txtConfirm = new TextBox();
            this.lblNotice = new Label();
            this.SuspendLayout();

            // toolbar
            this.toolbar.Name = "toolbar";
            this.toolbar.Dock = DockStyle.Top;
            this.toolbar.AutoSize = true;
            this.toolbar.Padding = new Padding(4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Text = "Tạo tài khoản";
            this.btnCreate.AutoSize = true;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Text = "Sửa";
            this.btnEdit.AutoSize = true;
            this.btnResetPwd.Name = "btnResetPwd";
            this.btnResetPwd.Text = "Đặt lại mật khẩu";
            this.btnResetPwd.AutoSize = true;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Lưu";
            this.btnSave.AutoSize = true;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Hủy";
            this.btnCancel.AutoSize = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.AutoSize = true;
            this.toolbar.Controls.Add(this.btnCreate);
            this.toolbar.Controls.Add(this.btnEdit);
            this.toolbar.Controls.Add(this.btnResetPwd);
            this.toolbar.Controls.Add(this.btnSave);
            this.toolbar.Controls.Add(this.btnCancel);
            this.toolbar.Controls.Add(this.btnRefresh);

            // tabs
            this.tabs.Name = "tabs";
            this.tabs.Dock = DockStyle.Fill;
            this.tabList.Name = "tabList";
            this.tabList.Text = "Danh sách tài khoản";
            this.tabDetail.Name = "tabDetail";
            this.tabDetail.Text = "Thông tin tài khoản";
            this.tabs.Controls.Add(this.tabList);
            this.tabs.Controls.Add(this.tabDetail);

            // searchPanel
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Dock = DockStyle.Top;
            this.searchPanel.AutoSize = true;
            this.searchPanel.Padding = new Padding(4);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Width = 240;
            this.txtKeyword.AccessibleName = "Tìm tài khoản";
            this.btnFind.Name = "btnFind";
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.AutoSize = true;
            this.searchPanel.Controls.Add(this.txtKeyword);
            this.searchPanel.Controls.Add(this.btnFind);

            // dgvAccounts
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.Dock = DockStyle.Fill;
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.MultiSelect = false;
            this.dgvAccounts.RowHeadersVisible = false;
            this.dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.BackgroundColor = Color.White;
            this.dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.tabList.Controls.Add(this.dgvAccounts);
            this.tabList.Controls.Add(this.searchPanel);

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Height = 190;
            this.header.Padding = new Padding(8);
            this.header.ColumnCount = 4;
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.RowCount = 5;
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));

            this.lblCode.Text = "Mã tài khoản";
            this.lblCode.Dock = DockStyle.Fill;
            this.lblCode.TextAlign = ContentAlignment.MiddleLeft;
            this.txtCode.Name = "txtCode";
            this.txtCode.Dock = DockStyle.Fill;
            this.txtCode.ReadOnly = true;

            this.lblUsername.Text = "Tên đăng nhập";
            this.lblUsername.Dock = DockStyle.Fill;
            this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Dock = DockStyle.Fill;
            this.txtUsername.MaxLength = 50;

            this.lblEmployee.Text = "Nhân viên";
            this.lblEmployee.Dock = DockStyle.Fill;
            this.lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Dock = DockStyle.Fill;
            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblRole.Text = "Vai trò";
            this.lblRole.Dock = DockStyle.Fill;
            this.lblRole.TextAlign = ContentAlignment.MiddleLeft;
            this.cboRole.Name = "cboRole";
            this.cboRole.Dock = DockStyle.Fill;
            this.cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblStatus.Text = "Trạng thái";
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Dock = DockStyle.Fill;
            this.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblPassword.Text = "Mật khẩu mới";
            this.lblPassword.Dock = DockStyle.Fill;
            this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Dock = DockStyle.Fill;
            this.txtPassword.MaxLength = 128;
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblConfirm.Text = "Xác nhận MK";
            this.lblConfirm.Dock = DockStyle.Fill;
            this.lblConfirm.TextAlign = ContentAlignment.MiddleLeft;
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Dock = DockStyle.Fill;
            this.txtConfirm.MaxLength = 128;
            this.txtConfirm.UseSystemPasswordChar = true;

            this.header.Controls.Add(this.lblCode, 0, 0);
            this.header.Controls.Add(this.txtCode, 1, 0);
            this.header.Controls.Add(this.lblUsername, 2, 0);
            this.header.Controls.Add(this.txtUsername, 3, 0);
            this.header.Controls.Add(this.lblEmployee, 0, 1);
            this.header.Controls.Add(this.cboEmployee, 1, 1);
            this.header.SetColumnSpan(this.cboEmployee, 3);
            this.header.Controls.Add(this.lblRole, 0, 2);
            this.header.Controls.Add(this.cboRole, 1, 2);
            this.header.Controls.Add(this.lblStatus, 2, 2);
            this.header.Controls.Add(this.cboStatus, 3, 2);
            this.header.Controls.Add(this.lblPassword, 0, 3);
            this.header.Controls.Add(this.txtPassword, 1, 3);
            this.header.Controls.Add(this.lblConfirm, 2, 3);
            this.header.Controls.Add(this.txtConfirm, 3, 3);

            // lblNotice
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Dock = DockStyle.Top;
            this.lblNotice.Height = 60;
            this.lblNotice.Padding = new Padding(10, 6, 10, 6);
            this.lblNotice.ForeColor = Color.FromArgb(26, 60, 86);
            this.lblNotice.Text = "Lưu ý: Mật khẩu từ 6 đến 128 ký tự và không hiển thị lại sau khi lưu. Thay đổi vai trò/mật khẩu có hiệu lực từ lần đăng nhập tiếp theo.";

            this.tabDetail.Controls.Add(this.lblNotice);
            this.tabDetail.Controls.Add(this.header);

            // form
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.toolbar);
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(780, 520);
            this.Name = "frmTaiKhoan";
            this.Text = "Quản lý tài khoản";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
