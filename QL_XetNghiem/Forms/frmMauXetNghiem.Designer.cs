using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmMauXetNghiem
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
        private DataGridView dgvSamples;
        private TableLayoutPanel header;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblSlip;
        private ComboBox cboSlip;
        private Label lblSampleType;
        private ComboBox cboSampleType;
        private Label lblTime;
        private DateTimePicker dtpTime;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblNote;
        private TextBox txtNote;
        private Label lblTestsTitle;
        private DataGridView dgvTests;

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
            this.dgvSamples = new DataGridView();
            this.header = new TableLayoutPanel();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblSlip = new Label();
            this.cboSlip = new ComboBox();
            this.lblSampleType = new Label();
            this.cboSampleType = new ComboBox();
            this.lblTime = new Label();
            this.dtpTime = new DateTimePicker();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblStatus = new Label();
            this.cboStatus = new ComboBox();
            this.lblNote = new Label();
            this.txtNote = new TextBox();
            this.lblTestsTitle = new Label();
            this.dgvTests = new DataGridView();
            this.SuspendLayout();

            // toolbar
            this.toolbar.Name = "toolbar";
            this.toolbar.Dock = DockStyle.Top;
            this.toolbar.AutoSize = true;
            this.toolbar.Padding = new Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Thêm mẫu";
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
            this.btnDelete.Text = "Xóa mẫu";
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
            this.tabList.Text = "Danh sách mẫu";
            this.tabDetail.Name = "tabDetail";
            this.tabDetail.Text = "Thông tin mẫu";
            this.tabs.Controls.Add(this.tabList);
            this.tabs.Controls.Add(this.tabDetail);

            // searchPanel
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Dock = DockStyle.Top;
            this.searchPanel.AutoSize = true;
            this.searchPanel.Padding = new Padding(4);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Width = 240;
            this.txtKeyword.AccessibleName = "Tìm mẫu";
            this.btnFind.Name = "btnFind";
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.AutoSize = true;
            this.searchPanel.Controls.Add(this.txtKeyword);
            this.searchPanel.Controls.Add(this.btnFind);

            // dgvSamples
            this.dgvSamples.Name = "dgvSamples";
            this.dgvSamples.Dock = DockStyle.Fill;
            this.dgvSamples.ReadOnly = true;
            this.dgvSamples.AllowUserToAddRows = false;
            this.dgvSamples.AllowUserToDeleteRows = false;
            this.dgvSamples.MultiSelect = false;
            this.dgvSamples.RowHeadersVisible = false;
            this.dgvSamples.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSamples.BackgroundColor = Color.White;
            this.dgvSamples.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.tabList.Controls.Add(this.dgvSamples);
            this.tabList.Controls.Add(this.searchPanel);

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Height = 148;
            this.header.Padding = new Padding(8);
            this.header.ColumnCount = 4;
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            this.header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.header.RowCount = 4;
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            this.header.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));

            this.lblCode.Text = "Mã mẫu";
            this.lblCode.Dock = DockStyle.Fill;
            this.lblCode.TextAlign = ContentAlignment.MiddleLeft;
            this.txtCode.Name = "txtCode";
            this.txtCode.Dock = DockStyle.Fill;
            this.txtCode.ReadOnly = true;

            this.lblSlip.Text = "Phiếu xét nghiệm";
            this.lblSlip.Dock = DockStyle.Fill;
            this.lblSlip.TextAlign = ContentAlignment.MiddleLeft;
            this.cboSlip.Name = "cboSlip";
            this.cboSlip.Dock = DockStyle.Fill;
            this.cboSlip.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblSampleType.Text = "Loại mẫu";
            this.lblSampleType.Dock = DockStyle.Fill;
            this.lblSampleType.TextAlign = ContentAlignment.MiddleLeft;
            this.cboSampleType.Name = "cboSampleType";
            this.cboSampleType.Dock = DockStyle.Fill;
            this.cboSampleType.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblTime.Text = "Thời gian lấy";
            this.lblTime.Dock = DockStyle.Fill;
            this.lblTime.TextAlign = ContentAlignment.MiddleLeft;
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.Dock = DockStyle.Fill;
            this.dtpTime.Format = DateTimePickerFormat.Custom;
            this.dtpTime.CustomFormat = "dd/MM/yyyy HH:mm";

            this.lblEmployee.Text = "NV lấy mẫu";
            this.lblEmployee.Dock = DockStyle.Fill;
            this.lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Dock = DockStyle.Fill;
            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblStatus.Text = "Trạng thái";
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Dock = DockStyle.Fill;
            this.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblNote.Text = "Ghi chú";
            this.lblNote.Dock = DockStyle.Fill;
            this.lblNote.TextAlign = ContentAlignment.MiddleLeft;
            this.txtNote.Name = "txtNote";
            this.txtNote.Dock = DockStyle.Fill;
            this.txtNote.MaxLength = 250;

            this.header.Controls.Add(this.lblCode, 0, 0);
            this.header.Controls.Add(this.txtCode, 1, 0);
            this.header.Controls.Add(this.lblSlip, 2, 0);
            this.header.Controls.Add(this.cboSlip, 3, 0);
            this.header.Controls.Add(this.lblSampleType, 0, 1);
            this.header.Controls.Add(this.cboSampleType, 1, 1);
            this.header.Controls.Add(this.lblTime, 2, 1);
            this.header.Controls.Add(this.dtpTime, 3, 1);
            this.header.Controls.Add(this.lblEmployee, 0, 2);
            this.header.Controls.Add(this.cboEmployee, 1, 2);
            this.header.Controls.Add(this.lblStatus, 2, 2);
            this.header.Controls.Add(this.cboStatus, 3, 2);
            this.header.Controls.Add(this.lblNote, 0, 3);
            this.header.Controls.Add(this.txtNote, 1, 3);
            this.header.SetColumnSpan(this.txtNote, 3);

            // lblTestsTitle
            this.lblTestsTitle.Name = "lblTestsTitle";
            this.lblTestsTitle.Text = "Các xét nghiệm thuộc phiếu:";
            this.lblTestsTitle.Dock = DockStyle.Top;
            this.lblTestsTitle.Height = 28;
            this.lblTestsTitle.Padding = new Padding(8, 4, 0, 0);
            this.lblTestsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTestsTitle.ForeColor = Color.FromArgb(26, 60, 86);

            // dgvTests
            this.dgvTests.Name = "dgvTests";
            this.dgvTests.Dock = DockStyle.Fill;
            this.dgvTests.ReadOnly = true;
            this.dgvTests.AllowUserToAddRows = false;
            this.dgvTests.AllowUserToDeleteRows = false;
            this.dgvTests.MultiSelect = false;
            this.dgvTests.RowHeadersVisible = false;
            this.dgvTests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTests.BackgroundColor = Color.White;
            this.dgvTests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            this.tabDetail.Controls.Add(this.dgvTests);
            this.tabDetail.Controls.Add(this.lblTestsTitle);
            this.tabDetail.Controls.Add(this.header);

            // form
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.toolbar);
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(780, 540);
            this.Name = "frmMauXetNghiem";
            this.Text = "Mẫu xét nghiệm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
