using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmHoaDon
    {
        private FlowLayoutPanel toolbar;
        private Button btnCreate;
        private Button btnEditDiscount;
        private Button btnPay;
        private Button btnSave;
        private Button btnCancel;
        private Button btnDelete;
        private Button btnRefresh;
        private TabControl tabs;
        private TabPage tabList;
        private TabPage tabDetail;
        private FlowLayoutPanel searchPanel;
        private TextBox txtKeyword;
        private Button btnFind;
        private DataGridView dgvInvoices;
        private TableLayoutPanel header;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblStatus;
        private TextBox txtStatus;
        private Label lblSlip;
        private ComboBox cboSlip;
        private Label lblTotal;
        private TextBox txtTotal;
        private Label lblDiscount;
        private TextBox txtDiscount;
        private Label lblNet;
        private TextBox txtNet;
        private Label lblMethod;
        private ComboBox cboMethod;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblPayDate;
        private DateTimePicker dtpPayDate;
        private Label lblDetailsTitle;
        private DataGridView dgvDetails;

        private void InitializeComponent()
        {
            this.toolbar = new FlowLayoutPanel();
            this.btnCreate = new Button();
            this.btnEditDiscount = new Button();
            this.btnPay = new Button();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.btnDelete = new Button();
            this.btnRefresh = new Button();
            this.tabs = new TabControl();
            this.tabList = new TabPage();
            this.tabDetail = new TabPage();
            this.searchPanel = new FlowLayoutPanel();
            this.txtKeyword = new TextBox();
            this.btnFind = new Button();
            this.dgvInvoices = new DataGridView();
            this.header = new TableLayoutPanel();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblStatus = new Label();
            this.txtStatus = new TextBox();
            this.lblSlip = new Label();
            this.cboSlip = new ComboBox();
            this.lblTotal = new Label();
            this.txtTotal = new TextBox();
            this.lblDiscount = new Label();
            this.txtDiscount = new TextBox();
            this.lblNet = new Label();
            this.txtNet = new TextBox();
            this.lblMethod = new Label();
            this.cboMethod = new ComboBox();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblPayDate = new Label();
            this.dtpPayDate = new DateTimePicker();
            this.lblDetailsTitle = new Label();
            this.dgvDetails = new DataGridView();
            this.SuspendLayout();

            // toolbar
            this.toolbar.Name = "toolbar";
            this.toolbar.Dock = DockStyle.Top;
            this.toolbar.AutoSize = true;
            this.toolbar.Padding = new Padding(4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Text = "Tạo hóa đơn";
            this.btnCreate.AutoSize = true;
            this.btnEditDiscount.Name = "btnEditDiscount";
            this.btnEditDiscount.Text = "Sửa giảm giá";
            this.btnEditDiscount.AutoSize = true;
            this.btnPay.Name = "btnPay";
            this.btnPay.Text = "Thanh toán";
            this.btnPay.AutoSize = true;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Lưu";
            this.btnSave.AutoSize = true;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Hủy";
            this.btnCancel.AutoSize = true;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Xóa hóa đơn";
            this.btnDelete.AutoSize = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.AutoSize = true;
            this.toolbar.Controls.Add(this.btnCreate);
            this.toolbar.Controls.Add(this.btnEditDiscount);
            this.toolbar.Controls.Add(this.btnPay);
            this.toolbar.Controls.Add(this.btnSave);
            this.toolbar.Controls.Add(this.btnCancel);
            this.toolbar.Controls.Add(this.btnDelete);
            this.toolbar.Controls.Add(this.btnRefresh);

            // tabs
            this.tabs.Name = "tabs";
            this.tabs.Dock = DockStyle.Fill;
            this.tabList.Name = "tabList";
            this.tabList.Text = "Danh sách hóa đơn";
            this.tabDetail.Name = "tabDetail";
            this.tabDetail.Text = "Chi tiết hóa đơn";
            this.tabs.Controls.Add(this.tabList);
            this.tabs.Controls.Add(this.tabDetail);

            // searchPanel
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Dock = DockStyle.Top;
            this.searchPanel.AutoSize = true;
            this.searchPanel.Padding = new Padding(4);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Width = 240;
            this.txtKeyword.AccessibleName = "Tìm hóa đơn";
            this.btnFind.Name = "btnFind";
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.AutoSize = true;
            this.searchPanel.Controls.Add(this.txtKeyword);
            this.searchPanel.Controls.Add(this.btnFind);

            // dgvInvoices
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.Dock = DockStyle.Fill;
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.AllowUserToAddRows = false;
            this.dgvInvoices.AllowUserToDeleteRows = false;
            this.dgvInvoices.MultiSelect = false;
            this.dgvInvoices.RowHeadersVisible = false;
            this.dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoices.BackgroundColor = Color.White;
            this.dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.tabList.Controls.Add(this.dgvInvoices);
            this.tabList.Controls.Add(this.searchPanel);

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Height = 186;
            this.header.Padding = new Padding(8);
            this.header.ColumnCount = 4;
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.RowCount = 5;
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));

            this.lblCode.Text = "Mã hóa đơn";
            this.lblCode.Dock = DockStyle.Fill;
            this.lblCode.TextAlign = ContentAlignment.MiddleLeft;
            this.txtCode.Name = "txtCode";
            this.txtCode.Dock = DockStyle.Fill;
            this.txtCode.ReadOnly = true;

            this.lblStatus.Text = "Trạng thái";
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Dock = DockStyle.Fill;
            this.txtStatus.ReadOnly = true;

            this.lblSlip.Text = "Phiếu xét nghiệm";
            this.lblSlip.Dock = DockStyle.Fill;
            this.lblSlip.TextAlign = ContentAlignment.MiddleLeft;
            this.cboSlip.Name = "cboSlip";
            this.cboSlip.Dock = DockStyle.Fill;
            this.cboSlip.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblTotal.Text = "Tổng tiền";
            this.lblTotal.Dock = DockStyle.Fill;
            this.lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Dock = DockStyle.Fill;
            this.txtTotal.ReadOnly = true;
            this.txtTotal.TextAlign = HorizontalAlignment.Right;

            this.lblDiscount.Text = "Giảm giá";
            this.lblDiscount.Dock = DockStyle.Fill;
            this.lblDiscount.TextAlign = ContentAlignment.MiddleLeft;
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Dock = DockStyle.Fill;
            this.txtDiscount.TextAlign = HorizontalAlignment.Right;

            this.lblNet.Text = "Thành tiền";
            this.lblNet.Dock = DockStyle.Fill;
            this.lblNet.TextAlign = ContentAlignment.MiddleLeft;
            this.txtNet.Name = "txtNet";
            this.txtNet.Dock = DockStyle.Fill;
            this.txtNet.ReadOnly = true;
            this.txtNet.TextAlign = HorizontalAlignment.Right;

            this.lblMethod.Text = "Phương thức TT";
            this.lblMethod.Dock = DockStyle.Fill;
            this.lblMethod.TextAlign = ContentAlignment.MiddleLeft;
            this.cboMethod.Name = "cboMethod";
            this.cboMethod.Dock = DockStyle.Fill;
            this.cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblEmployee.Text = "NV thu tiền";
            this.lblEmployee.Dock = DockStyle.Fill;
            this.lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Dock = DockStyle.Fill;
            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblPayDate.Text = "Ngày thanh toán";
            this.lblPayDate.Dock = DockStyle.Fill;
            this.lblPayDate.TextAlign = ContentAlignment.MiddleLeft;
            this.dtpPayDate.Name = "dtpPayDate";
            this.dtpPayDate.Dock = DockStyle.Fill;
            this.dtpPayDate.Format = DateTimePickerFormat.Custom;
            this.dtpPayDate.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpPayDate.ShowCheckBox = true;

            this.header.Controls.Add(this.lblCode, 0, 0);
            this.header.Controls.Add(this.txtCode, 1, 0);
            this.header.Controls.Add(this.lblStatus, 2, 0);
            this.header.Controls.Add(this.txtStatus, 3, 0);
            this.header.Controls.Add(this.lblSlip, 0, 1);
            this.header.Controls.Add(this.cboSlip, 1, 1);
            this.header.SetColumnSpan(this.cboSlip, 3);
            this.header.Controls.Add(this.lblTotal, 0, 2);
            this.header.Controls.Add(this.txtTotal, 1, 2);
            this.header.Controls.Add(this.lblDiscount, 2, 2);
            this.header.Controls.Add(this.txtDiscount, 3, 2);
            this.header.Controls.Add(this.lblNet, 0, 3);
            this.header.Controls.Add(this.txtNet, 1, 3);
            this.header.Controls.Add(this.lblMethod, 2, 3);
            this.header.Controls.Add(this.cboMethod, 3, 3);
            this.header.Controls.Add(this.lblEmployee, 0, 4);
            this.header.Controls.Add(this.cboEmployee, 1, 4);
            this.header.Controls.Add(this.lblPayDate, 2, 4);
            this.header.Controls.Add(this.dtpPayDate, 3, 4);

            // lblDetailsTitle
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Text = "Chi tiết xét nghiệm của phiếu:";
            this.lblDetailsTitle.Dock = DockStyle.Top;
            this.lblDetailsTitle.Height = 28;
            this.lblDetailsTitle.Padding = new Padding(8, 4, 0, 0);
            this.lblDetailsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = Color.FromArgb(26, 60, 86);

            // dgvDetails
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.Dock = DockStyle.Fill;
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.BackgroundColor = Color.White;
            this.dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            this.tabDetail.Controls.Add(this.dgvDetails);
            this.tabDetail.Controls.Add(this.lblDetailsTitle);
            this.tabDetail.Controls.Add(this.header);

            // form
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.toolbar);
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(800, 540);
            this.Name = "frmHoaDon";
            this.Text = "Hóa đơn";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
