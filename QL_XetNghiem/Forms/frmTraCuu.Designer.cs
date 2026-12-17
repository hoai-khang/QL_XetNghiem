using System.Drawing;
using System.Windows.Forms;

namespace QL_XetNghiem.Forms
{
    partial class frmTraCuu
    {
        private TabControl tabs;

        private TabPage tabPatients;
        private FlowLayoutPanel pnlPatientsFilter;
        private TextBox txtPatientKey;
        private Button btnPatientSearch;
        private Button btnPatientRefresh;
        private Button btnPatientDetail;
        private DataGridView dgvPatients;

        private TabPage tabSlips;
        private FlowLayoutPanel pnlSlipsFilter;
        private TextBox txtSlipKey;
        private ComboBox cboSlipStatus;
        private DateTimePicker dtpSlipFrom;
        private DateTimePicker dtpSlipTo;
        private Button btnSlipSearch;
        private Button btnSlipRefresh;
        private Button btnSlipDetail;
        private DataGridView dgvSlips;

        private TabPage tabSamples;
        private FlowLayoutPanel pnlSamplesFilter;
        private TextBox txtSampleKey;
        private ComboBox cboSampleStatus;
        private Button btnSampleSearch;
        private Button btnSampleRefresh;
        private Button btnSampleDetail;
        private DataGridView dgvSamples;

        private TabPage tabResults;
        private FlowLayoutPanel pnlResultsFilter;
        private TextBox txtResultKey;
        private Button btnResultSearch;
        private Button btnResultRefresh;
        private Button btnResultDetail;
        private DataGridView dgvResults;

        private TabPage tabInvoices;
        private FlowLayoutPanel pnlInvoicesFilter;
        private TextBox txtInvoiceKey;
        private ComboBox cboInvoiceStatus;
        private Button btnInvoiceSearch;
        private Button btnInvoiceRefresh;
        private Button btnInvoiceDetail;
        private DataGridView dgvInvoices;

        private void InitializeComponent()
        {
            this.tabs = new TabControl();

            this.tabPatients = new TabPage("Bệnh nhân");
            this.pnlPatientsFilter = new FlowLayoutPanel();
            this.txtPatientKey = new TextBox();
            this.btnPatientSearch = new Button();
            this.btnPatientRefresh = new Button();
            this.btnPatientDetail = new Button();
            this.dgvPatients = CreateGrid("dgvPatients");

            this.tabSlips = new TabPage("Phiếu xét nghiệm");
            this.pnlSlipsFilter = new FlowLayoutPanel();
            this.txtSlipKey = new TextBox();
            this.cboSlipStatus = new ComboBox();
            this.dtpSlipFrom = new DateTimePicker();
            this.dtpSlipTo = new DateTimePicker();
            this.btnSlipSearch = new Button();
            this.btnSlipRefresh = new Button();
            this.btnSlipDetail = new Button();
            this.dgvSlips = CreateGrid("dgvSlips");

            this.tabSamples = new TabPage("Mẫu xét nghiệm");
            this.pnlSamplesFilter = new FlowLayoutPanel();
            this.txtSampleKey = new TextBox();
            this.cboSampleStatus = new ComboBox();
            this.btnSampleSearch = new Button();
            this.btnSampleRefresh = new Button();
            this.btnSampleDetail = new Button();
            this.dgvSamples = CreateGrid("dgvSamples");

            this.tabResults = new TabPage("Kết quả xét nghiệm");
            this.pnlResultsFilter = new FlowLayoutPanel();
            this.txtResultKey = new TextBox();
            this.btnResultSearch = new Button();
            this.btnResultRefresh = new Button();
            this.btnResultDetail = new Button();
            this.dgvResults = CreateGrid("dgvResults");

            this.tabInvoices = new TabPage("Hóa đơn");
            this.pnlInvoicesFilter = new FlowLayoutPanel();
            this.txtInvoiceKey = new TextBox();
            this.cboInvoiceStatus = new ComboBox();
            this.btnInvoiceSearch = new Button();
            this.btnInvoiceRefresh = new Button();
            this.btnInvoiceDetail = new Button();
            this.dgvInvoices = CreateGrid("dgvInvoices");

            this.SuspendLayout();

            this.tabs.Name = "tabs";
            this.tabs.Dock = DockStyle.Fill;

            // Tab Bệnh nhân
            ConfigureFilter(this.pnlPatientsFilter);
            this.txtPatientKey.Name = "txtPatientKey";
            this.txtPatientKey.Width = 220;
            this.txtPatientKey.AccessibleName = "Từ khóa bệnh nhân";
            ConfigureButton(this.btnPatientSearch, "btnPatientSearch", "Tìm kiếm");
            ConfigureButton(this.btnPatientRefresh, "btnPatientRefresh", "Làm mới");
            ConfigureButton(this.btnPatientDetail, "btnPatientDetail", "Xem chi tiết");
            this.pnlPatientsFilter.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(4, 7, 2, 0) },
                this.txtPatientKey, this.btnPatientSearch, this.btnPatientRefresh, this.btnPatientDetail
            });
            this.tabPatients.Name = "tabPatients";
            this.tabPatients.Controls.Add(this.dgvPatients);
            this.tabPatients.Controls.Add(this.pnlPatientsFilter);

            // Tab Phiếu xét nghiệm
            ConfigureFilter(this.pnlSlipsFilter);
            this.txtSlipKey.Name = "txtSlipKey";
            this.txtSlipKey.Width = 170;
            this.txtSlipKey.AccessibleName = "Từ khóa phiếu xét nghiệm";
            this.cboSlipStatus.Name = "cboSlipStatus";
            this.cboSlipStatus.Width = 140;
            this.cboSlipStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.dtpSlipFrom.Name = "dtpSlipFrom";
            this.dtpSlipFrom.Width = 125;
            this.dtpSlipFrom.Format = DateTimePickerFormat.Custom;
            this.dtpSlipFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpSlipFrom.ShowCheckBox = true;
            this.dtpSlipFrom.Checked = false;
            this.dtpSlipTo.Name = "dtpSlipTo";
            this.dtpSlipTo.Width = 125;
            this.dtpSlipTo.Format = DateTimePickerFormat.Custom;
            this.dtpSlipTo.CustomFormat = "dd/MM/yyyy";
            this.dtpSlipTo.ShowCheckBox = true;
            this.dtpSlipTo.Checked = false;
            ConfigureButton(this.btnSlipSearch, "btnSlipSearch", "Tìm kiếm");
            ConfigureButton(this.btnSlipRefresh, "btnSlipRefresh", "Làm mới");
            ConfigureButton(this.btnSlipDetail, "btnSlipDetail", "Xem chi tiết");
            this.pnlSlipsFilter.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(4, 7, 2, 0) },
                this.txtSlipKey,
                new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(6, 7, 2, 0) },
                this.cboSlipStatus,
                new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(6, 7, 2, 0) },
                this.dtpSlipFrom,
                new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(6, 7, 2, 0) },
                this.dtpSlipTo,
                this.btnSlipSearch, this.btnSlipRefresh, this.btnSlipDetail
            });
            this.tabSlips.Name = "tabSlips";
            this.tabSlips.Controls.Add(this.dgvSlips);
            this.tabSlips.Controls.Add(this.pnlSlipsFilter);

            // Tab Mẫu xét nghiệm
            ConfigureFilter(this.pnlSamplesFilter);
            this.txtSampleKey.Name = "txtSampleKey";
            this.txtSampleKey.Width = 200;
            this.txtSampleKey.AccessibleName = "Từ khóa mẫu xét nghiệm";
            this.cboSampleStatus.Name = "cboSampleStatus";
            this.cboSampleStatus.Width = 140;
            this.cboSampleStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            ConfigureButton(this.btnSampleSearch, "btnSampleSearch", "Tìm kiếm");
            ConfigureButton(this.btnSampleRefresh, "btnSampleRefresh", "Làm mới");
            ConfigureButton(this.btnSampleDetail, "btnSampleDetail", "Xem chi tiết");
            this.pnlSamplesFilter.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(4, 7, 2, 0) },
                this.txtSampleKey,
                new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(6, 7, 2, 0) },
                this.cboSampleStatus,
                this.btnSampleSearch, this.btnSampleRefresh, this.btnSampleDetail
            });
            this.tabSamples.Name = "tabSamples";
            this.tabSamples.Controls.Add(this.dgvSamples);
            this.tabSamples.Controls.Add(this.pnlSamplesFilter);

            // Tab Kết quả xét nghiệm
            ConfigureFilter(this.pnlResultsFilter);
            this.txtResultKey.Name = "txtResultKey";
            this.txtResultKey.Width = 220;
            this.txtResultKey.AccessibleName = "Từ khóa kết quả xét nghiệm";
            ConfigureButton(this.btnResultSearch, "btnResultSearch", "Tìm kiếm");
            ConfigureButton(this.btnResultRefresh, "btnResultRefresh", "Làm mới");
            ConfigureButton(this.btnResultDetail, "btnResultDetail", "Xem chi tiết");
            this.pnlResultsFilter.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(4, 7, 2, 0) },
                this.txtResultKey, this.btnResultSearch, this.btnResultRefresh, this.btnResultDetail
            });
            this.tabResults.Name = "tabResults";
            this.tabResults.Controls.Add(this.dgvResults);
            this.tabResults.Controls.Add(this.pnlResultsFilter);

            // Tab Hóa đơn
            ConfigureFilter(this.pnlInvoicesFilter);
            this.txtInvoiceKey.Name = "txtInvoiceKey";
            this.txtInvoiceKey.Width = 200;
            this.txtInvoiceKey.AccessibleName = "Từ khóa hóa đơn";
            this.cboInvoiceStatus.Name = "cboInvoiceStatus";
            this.cboInvoiceStatus.Width = 150;
            this.cboInvoiceStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            ConfigureButton(this.btnInvoiceSearch, "btnInvoiceSearch", "Tìm kiếm");
            ConfigureButton(this.btnInvoiceRefresh, "btnInvoiceRefresh", "Làm mới");
            ConfigureButton(this.btnInvoiceDetail, "btnInvoiceDetail", "Xem chi tiết");
            this.pnlInvoicesFilter.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(4, 7, 2, 0) },
                this.txtInvoiceKey,
                new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(6, 7, 2, 0) },
                this.cboInvoiceStatus,
                this.btnInvoiceSearch, this.btnInvoiceRefresh, this.btnInvoiceDetail
            });
            this.tabInvoices.Name = "tabInvoices";
            this.tabInvoices.Controls.Add(this.dgvInvoices);
            this.tabInvoices.Controls.Add(this.pnlInvoicesFilter);

            this.tabs.Controls.Add(this.tabPatients);
            this.tabs.Controls.Add(this.tabSlips);
            this.tabs.Controls.Add(this.tabSamples);
            this.tabs.Controls.Add(this.tabResults);
            this.tabs.Controls.Add(this.tabInvoices);

            this.Controls.Add(this.tabs);
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(920, 560);
            this.Name = "frmTraCuu";
            this.Text = "Tra cứu tổng hợp";
            this.ResumeLayout(false);
        }

        private static DataGridView CreateGrid(string name)
        {
            return new DataGridView
            {
                Name = name,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            };
        }

        private static void ConfigureFilter(FlowLayoutPanel panel)
        {
            panel.Dock = DockStyle.Top;
            panel.AutoSize = true;
            panel.Padding = new Padding(6);
            panel.WrapContents = true;
        }

        private static void ConfigureButton(Button button, string name, string text)
        {
            button.Name = name;
            button.Text = text;
            button.AutoSize = true;
        }
    }
}
