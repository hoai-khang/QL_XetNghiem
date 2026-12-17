using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QL_XetNghiem.Forms
{
    partial class frmThongKe
    {
        private FlowLayoutPanel filterPanel;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnStats;
        private Button btnRefresh;
        private Button btnPrint;

        private FlowLayoutPanel cardsPanel;
        private Panel cardPatients;
        private Label lblPatientsTitle;
        private Label lblPatientsValue;

        private Panel cardSlips;
        private Label lblSlipsTitle;
        private Label lblSlipsValue;

        private Panel cardSamples;
        private Label lblSamplesTitle;
        private Label lblSamplesValue;

        private Panel cardResults;
        private Label lblResultsTitle;
        private Label lblResultsValue;

        private Panel cardInvoices;
        private Label lblInvoicesTitle;
        private Label lblInvoicesValue;

        private Panel cardRevenue;
        private Label lblRevenueTitle;
        private Label lblRevenueValue;

        private TabControl tabs;
        private TabPage tabSlips;
        private SplitContainer splitSlips;
        private SplitContainer splitSlipGrids;
        private DataGridView dgvSlipStatus;
        private DataGridView dgvSlipByDate;
        private Chart chartSlips;

        private TabPage tabTests;
        private SplitContainer splitTests;
        private SplitContainer splitTestGrids;
        private DataGridView dgvTestUsage;
        private DataGridView dgvSampleStatus;
        private Chart chartTests;

        private TabPage tabRevenue;
        private SplitContainer splitRevenue;
        private SplitContainer splitRevenueGrids;
        private DataGridView dgvRevenueSummary;
        private DataGridView dgvRevenueByDate;
        private Chart chartRevenue;

        private void InitializeComponent()
        {
            this.filterPanel = new FlowLayoutPanel();
            this.dtpFrom = new DateTimePicker();
            this.dtpTo = new DateTimePicker();
            this.btnStats = new Button();
            this.btnRefresh = new Button();
            this.btnPrint = new Button();

            this.cardsPanel = new FlowLayoutPanel();
            this.cardPatients = CreateCard("cardPatients", "Tổng số bệnh nhân", out this.lblPatientsTitle, out this.lblPatientsValue);
            this.cardSlips = CreateCard("cardSlips", "Phiếu xét nghiệm", out this.lblSlipsTitle, out this.lblSlipsValue);
            this.cardSamples = CreateCard("cardSamples", "Mẫu xét nghiệm", out this.lblSamplesTitle, out this.lblSamplesValue);
            this.cardResults = CreateCard("cardResults", "Kết quả xét nghiệm", out this.lblResultsTitle, out this.lblResultsValue);
            this.cardInvoices = CreateCard("cardInvoices", "Hóa đơn", out this.lblInvoicesTitle, out this.lblInvoicesValue);
            this.cardRevenue = CreateCard("cardRevenue", "Doanh thu thực thu", out this.lblRevenueTitle, out this.lblRevenueValue);

            this.tabs = new TabControl();
            this.tabSlips = new TabPage("Phiếu xét nghiệm");
            this.splitSlips = new SplitContainer();
            this.splitSlipGrids = new SplitContainer();
            this.dgvSlipStatus = CreateGrid("dgvSlipStatus");
            this.dgvSlipByDate = CreateGrid("dgvSlipByDate");
            this.chartSlips = CreateChart("chartSlips", "Thống kê phiếu xét nghiệm theo trạng thái");

            this.tabTests = new TabPage("Xét nghiệm & Mẫu");
            this.splitTests = new SplitContainer();
            this.splitTestGrids = new SplitContainer();
            this.dgvTestUsage = CreateGrid("dgvTestUsage");
            this.dgvSampleStatus = CreateGrid("dgvSampleStatus");
            this.chartTests = CreateChart("chartTests", "Số lượt thực hiện theo loại xét nghiệm");

            this.tabRevenue = new TabPage("Doanh thu");
            this.splitRevenue = new SplitContainer();
            this.splitRevenueGrids = new SplitContainer();
            this.dgvRevenueSummary = CreateGrid("dgvRevenueSummary");
            this.dgvRevenueByDate = CreateGrid("dgvRevenueByDate");
            this.chartRevenue = CreateChart("chartRevenue", "Doanh thu thực thu theo ngày");

            this.SuspendLayout();

            // filterPanel
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Dock = DockStyle.Top;
            this.filterPanel.AutoSize = true;
            this.filterPanel.Padding = new Padding(8, 6, 8, 4);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Width = 130;
            this.dtpFrom.Format = DateTimePickerFormat.Custom;
            this.dtpFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.Checked = false;
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Width = 130;
            this.dtpTo.Format = DateTimePickerFormat.Custom;
            this.dtpTo.CustomFormat = "dd/MM/yyyy";
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.Checked = false;
            this.btnStats.Name = "btnStats";
            this.btnStats.Text = "Thống kê";
            this.btnStats.AutoSize = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.AutoSize = true;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Text = "In báo cáo";
            this.btnPrint.AutoSize = true;
            this.filterPanel.Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(4, 7, 2, 0) },
                this.dtpFrom,
                new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(8, 7, 2, 0) },
                this.dtpTo,
                this.btnStats, this.btnRefresh, this.btnPrint
            });

            // cardsPanel
            this.cardsPanel.Name = "cardsPanel";
            this.cardsPanel.Dock = DockStyle.Top;
            this.cardsPanel.AutoSize = true;
            this.cardsPanel.Padding = new Padding(8, 4, 8, 6);
            this.cardsPanel.BackColor = Color.FromArgb(245, 248, 250);
            this.cardsPanel.Controls.AddRange(new Control[]
            {
                this.cardPatients, this.cardSlips, this.cardSamples,
                this.cardResults, this.cardInvoices, this.cardRevenue
            });

            // tabs
            this.tabs.Name = "tabs";
            this.tabs.Dock = DockStyle.Fill;

            // Tab Slips
            this.tabSlips.Name = "tabSlips";
            ConfigureTabSplit(this.splitSlips, this.splitSlipGrids, this.dgvSlipStatus, this.dgvSlipByDate, this.chartSlips);
            this.tabSlips.Controls.Add(this.splitSlips);

            // Tab Tests
            this.tabTests.Name = "tabTests";
            ConfigureTabSplit(this.splitTests, this.splitTestGrids, this.dgvTestUsage, this.dgvSampleStatus, this.chartTests);
            this.tabTests.Controls.Add(this.splitTests);

            // Tab Revenue
            this.tabRevenue.Name = "tabRevenue";
            ConfigureTabSplit(this.splitRevenue, this.splitRevenueGrids, this.dgvRevenueSummary, this.dgvRevenueByDate, this.chartRevenue);
            this.tabRevenue.Controls.Add(this.splitRevenue);

            this.tabs.Controls.Add(this.tabSlips);
            this.tabs.Controls.Add(this.tabTests);
            this.tabs.Controls.Add(this.tabRevenue);

            this.Controls.Add(this.tabs);
            this.Controls.Add(this.cardsPanel);
            this.Controls.Add(this.filterPanel);
            this.Font = new Font("Segoe UI", 9.5F);
            this.ClientSize = new Size(940, 620);
            this.Name = "frmThongKe";
            this.Text = "Thống kê & Báo cáo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static Panel CreateCard(string name, string titleText, out Label titleLabel, out Label valueLabel)
        {
            var panel = new Panel
            {
                Name = name,
                Width = 205,
                Height = 70,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(4)
            };
            titleLabel = new Label
            {
                Text = titleText,
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(6, 4, 6, 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.SteelBlue
            };
            valueLabel = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Padding = new Padding(6, 0, 6, 4),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 60, 86)
            };
            panel.Controls.Add(valueLabel);
            panel.Controls.Add(titleLabel);
            return panel;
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

        private static Chart CreateChart(string name, string title)
        {
            var chart = new Chart { Name = name, Dock = DockStyle.Fill, BackColor = Color.White };
            var area = new ChartArea("Main");
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chart.ChartAreas.Add(area);
            chart.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Color.FromArgb(26, 60, 86)));
            var series = new Series("Data")
            {
                ChartType = SeriesChartType.Column,
                ChartArea = "Main",
                IsValueShownAsLabel = true,
                Color = Color.SteelBlue
            };
            chart.Series.Add(series);
            return chart;
        }

        private static void ConfigureTabSplit(SplitContainer outer, SplitContainer inner, DataGridView topGrid, DataGridView bottomGrid, Chart chart)
        {
            outer.Dock = DockStyle.Fill;
            outer.Orientation = Orientation.Vertical;
            outer.SplitterDistance = 470;

            inner.Dock = DockStyle.Fill;
            inner.Orientation = Orientation.Horizontal;
            inner.SplitterDistance = 175;
            inner.Panel1.Controls.Add(topGrid);
            inner.Panel2.Controls.Add(bottomGrid);

            outer.Panel1.Controls.Add(inner);
            outer.Panel2.Controls.Add(chart);
        }
    }
}
