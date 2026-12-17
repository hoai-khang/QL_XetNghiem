using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmKetQuaXetNghiem
    {
        private FlowLayoutPanel toolbar;
        private Button btnAdd;
        private Button btnEdit;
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
        private DataGridView dgvResults;
        private TableLayoutPanel header;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblSlipStatus;
        private TextBox txtSlipStatus;
        private Label lblSample;
        private ComboBox cboSample;
        private Label lblTest;
        private ComboBox cboTest;
        private Label lblResult;
        private TextBox txtResult;
        private Label lblUnit;
        private TextBox txtUnit;
        private Label lblRef;
        private TextBox txtRef;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblNote;
        private TextBox txtNote;
        private Label lblInfo;

        private void InitializeComponent()
        {
            this.toolbar = new FlowLayoutPanel();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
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
            this.dgvResults = new DataGridView();
            this.header = new TableLayoutPanel();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblSlipStatus = new Label();
            this.txtSlipStatus = new TextBox();
            this.lblSample = new Label();
            this.cboSample = new ComboBox();
            this.lblTest = new Label();
            this.cboTest = new ComboBox();
            this.lblResult = new Label();
            this.txtResult = new TextBox();
            this.lblUnit = new Label();
            this.txtUnit = new TextBox();
            this.lblRef = new Label();
            this.txtRef = new TextBox();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblDate = new Label();
            this.dtpDate = new DateTimePicker();
            this.lblNote = new Label();
            this.txtNote = new TextBox();
            this.lblInfo = new Label();
            this.SuspendLayout();

            // toolbar
            this.toolbar.Name = "toolbar";
            this.toolbar.Dock = DockStyle.Top;
            this.toolbar.AutoSize = true;
            this.toolbar.Padding = new Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Thêm kết quả";
            this.btnAdd.AutoSize = true;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Text = "Sửa";
            this.btnEdit.AutoSize = true;
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Lưu";
            this.btnSave.AutoSize = true;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Hủy";
            this.btnCancel.AutoSize = true;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Xóa kết quả";
            this.btnDelete.AutoSize = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.AutoSize = true;
            this.toolbar.Controls.Add(this.btnAdd);
            this.toolbar.Controls.Add(this.btnEdit);
            this.toolbar.Controls.Add(this.btnSave);
            this.toolbar.Controls.Add(this.btnCancel);
            this.toolbar.Controls.Add(this.btnDelete);
            this.toolbar.Controls.Add(this.btnRefresh);

            // tabs
            this.tabs.Name = "tabs";
            this.tabs.Dock = DockStyle.Fill;
            this.tabList.Name = "tabList";
            this.tabList.Text = "Danh sách kết quả";
            this.tabDetail.Name = "tabDetail";
            this.tabDetail.Text = "Chi tiết kết quả";
            this.tabs.Controls.Add(this.tabList);
            this.tabs.Controls.Add(this.tabDetail);

            // searchPanel
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Dock = DockStyle.Top;
            this.searchPanel.AutoSize = true;
            this.searchPanel.Padding = new Padding(4);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Width = 240;
            this.txtKeyword.AccessibleName = "Tìm kết quả";
            this.btnFind.Name = "btnFind";
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.AutoSize = true;
            this.searchPanel.Controls.Add(this.txtKeyword);
            this.searchPanel.Controls.Add(this.btnFind);

            // dgvResults
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.Dock = DockStyle.Fill;
            this.dgvResults.ReadOnly = true;
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.MultiSelect = false;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.BackgroundColor = Color.White;
            this.dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.tabList.Controls.Add(this.dgvResults);
            this.tabList.Controls.Add(this.searchPanel);

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Height = 220;
            this.header.Padding = new Padding(8);
            this.header.ColumnCount = 4;
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.RowCount = 6;
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));

            this.lblCode.Text = "Mã kết quả";
            this.lblCode.Dock = DockStyle.Fill;
            this.lblCode.TextAlign = ContentAlignment.MiddleLeft;
            this.txtCode.Name = "txtCode";
            this.txtCode.Dock = DockStyle.Fill;
            this.txtCode.ReadOnly = true;

            this.lblSlipStatus.Text = "Trạng thái phiếu";
            this.lblSlipStatus.Dock = DockStyle.Fill;
            this.lblSlipStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.txtSlipStatus.Name = "txtSlipStatus";
            this.txtSlipStatus.Dock = DockStyle.Fill;
            this.txtSlipStatus.ReadOnly = true;

            this.lblSample.Text = "Mẫu xét nghiệm";
            this.lblSample.Dock = DockStyle.Fill;
            this.lblSample.TextAlign = ContentAlignment.MiddleLeft;
            this.cboSample.Name = "cboSample";
            this.cboSample.Dock = DockStyle.Fill;
            this.cboSample.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblTest.Text = "Xét nghiệm";
            this.lblTest.Dock = DockStyle.Fill;
            this.lblTest.TextAlign = ContentAlignment.MiddleLeft;
            this.cboTest.Name = "cboTest";
            this.cboTest.Dock = DockStyle.Fill;
            this.cboTest.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblResult.Text = "Kết quả";
            this.lblResult.Dock = DockStyle.Fill;
            this.lblResult.TextAlign = ContentAlignment.MiddleLeft;
            this.txtResult.Name = "txtResult";
            this.txtResult.Dock = DockStyle.Fill;
            this.txtResult.MaxLength = 150;

            this.lblUnit.Text = "Đơn vị";
            this.lblUnit.Dock = DockStyle.Fill;
            this.lblUnit.TextAlign = ContentAlignment.MiddleLeft;
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Dock = DockStyle.Fill;
            this.txtUnit.MaxLength = 30;

            this.lblRef.Text = "Giá trị tham chiếu";
            this.lblRef.Dock = DockStyle.Fill;
            this.lblRef.TextAlign = ContentAlignment.MiddleLeft;
            this.txtRef.Name = "txtRef";
            this.txtRef.Dock = DockStyle.Fill;
            this.txtRef.MaxLength = 100;

            this.lblEmployee.Text = "NV thực hiện";
            this.lblEmployee.Dock = DockStyle.Fill;
            this.lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Dock = DockStyle.Fill;
            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblDate.Text = "Ngày thực hiện";
            this.lblDate.Dock = DockStyle.Fill;
            this.lblDate.TextAlign = ContentAlignment.MiddleLeft;
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Dock = DockStyle.Fill;
            this.dtpDate.Format = DateTimePickerFormat.Custom;
            this.dtpDate.CustomFormat = "dd/MM/yyyy HH:mm";

            this.lblNote.Text = "Ghi chú";
            this.lblNote.Dock = DockStyle.Fill;
            this.lblNote.TextAlign = ContentAlignment.MiddleLeft;
            this.txtNote.Name = "txtNote";
            this.txtNote.Dock = DockStyle.Fill;
            this.txtNote.MaxLength = 250;

            this.header.Controls.Add(this.lblCode, 0, 0);
            this.header.Controls.Add(this.txtCode, 1, 0);
            this.header.Controls.Add(this.lblSlipStatus, 2, 0);
            this.header.Controls.Add(this.txtSlipStatus, 3, 0);
            this.header.Controls.Add(this.lblSample, 0, 1);
            this.header.Controls.Add(this.cboSample, 1, 1);
            this.header.SetColumnSpan(this.cboSample, 3);
            this.header.Controls.Add(this.lblTest, 0, 2);
            this.header.Controls.Add(this.cboTest, 1, 2);
            this.header.SetColumnSpan(this.cboTest, 3);
            this.header.Controls.Add(this.lblResult, 0, 3);
            this.header.Controls.Add(this.txtResult, 1, 3);
            this.header.Controls.Add(this.lblUnit, 2, 3);
            this.header.Controls.Add(this.txtUnit, 3, 3);
            this.header.Controls.Add(this.lblRef, 0, 4);
            this.header.Controls.Add(this.txtRef, 1, 4);
            this.header.Controls.Add(this.lblEmployee, 2, 4);
            this.header.Controls.Add(this.cboEmployee, 3, 4);
            this.header.Controls.Add(this.lblDate, 0, 5);
            this.header.Controls.Add(this.dtpDate, 1, 5);
            this.header.Controls.Add(this.lblNote, 2, 5);
            this.header.Controls.Add(this.txtNote, 3, 5);

            // lblInfo
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Dock = DockStyle.Top;
            this.lblInfo.Height = 60;
            this.lblInfo.Padding = new Padding(10, 6, 10, 6);
            this.lblInfo.ForeColor = Color.FromArgb(26, 60, 86);

            this.tabDetail.Controls.Add(this.lblInfo);
            this.tabDetail.Controls.Add(this.header);

            // form
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.toolbar);
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(800, 540);
            this.Name = "frmKetQuaXetNghiem";
            this.Text = "Kết quả xét nghiệm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
