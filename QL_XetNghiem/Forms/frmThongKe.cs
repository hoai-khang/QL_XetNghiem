using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmThongKe : Form
    {
        private bool canPatients, canSlips, canLab, canRevenue;
        private ThongKeDAL.OverviewStats lastOverview;
        private DataTable dtSlipStatus, dtSlipByDate, dtTestUsage, dtSampleStatus, dtRevenueSummary, dtRevenueByDate;
        private DateTime? lastFrom, lastTo;
        private List<string> printLines;
        private int printLineIndex;

        public frmThongKe()
        {
            InitializeComponent();
            btnStats.Click += (s, e) => Run(LoadAll);
            btnRefresh.Click += (s, e) => Run(() =>
            {
                dtpFrom.Checked = false;
                dtpTo.Checked = false;
                LoadAll();
            });
            btnPrint.Click += (s, e) => Run(PrintReport);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            var user = UserSession.Current;
            if (user == null || (user.VaiTro != "Admin" && user.VaiTro != "TiepNhan" && user.VaiTro != "XetNghiem"))
            {
                Close();
                return;
            }

            ApplyRolePermissions(user.VaiTro);
            Run(LoadAll);
        }

        private void ApplyRolePermissions(string role)
        {
            bool admin = role == "Admin";
            bool reception = role == "TiepNhan";
            bool lab = role == "XetNghiem";

            canPatients = admin || reception;
            canSlips = admin || reception || lab;
            canLab = admin || lab;
            canRevenue = admin || reception;

            cardPatients.Visible = canPatients;
            cardSlips.Visible = canSlips;
            cardSamples.Visible = canLab;
            cardResults.Visible = canLab;
            cardInvoices.Visible = canRevenue;
            cardRevenue.Visible = canRevenue;

            tabs.TabPages.Clear();
            if (canSlips) tabs.TabPages.Add(tabSlips);
            if (canLab) tabs.TabPages.Add(tabTests);
            if (canRevenue) tabs.TabPages.Add(tabRevenue);
        }

        private void LoadAll()
        {
            lastFrom = dtpFrom.Checked ? dtpFrom.Value.Date : (DateTime?)null;
            lastTo = dtpTo.Checked ? dtpTo.Value.Date : (DateTime?)null;

            lastOverview = ThongKeDAL.GetOverview(lastFrom, lastTo);

            if (canPatients)
            {
                lblPatientsTitle.Text = lastOverview.HasDateFilter
                    ? "Số bệnh nhân có phát sinh phiếu trong kỳ"
                    : "Tổng số bệnh nhân";
                lblPatientsValue.Text = (lastOverview.TongBenhNhan ?? 0).ToString("N0");
            }

            if (canSlips)
            {
                lblSlipsValue.Text = string.Format("{0:N0} (HT: {1:N0})",
                    lastOverview.TongPhieu, lastOverview.TongPhieuHoanThanh);

                dtSlipStatus = ThongKeDAL.GetSlipStatsByStatus(lastFrom, lastTo);
                dgvSlipStatus.DataSource = dtSlipStatus;
                SetHeaders(dgvSlipStatus, new[] { "TrangThai", "SoLuong" }, new[] { "Trạng thái phiếu", "Số lượng" });

                dtSlipByDate = ThongKeDAL.GetSlipStatsByDate(lastFrom, lastTo);
                dgvSlipByDate.DataSource = dtSlipByDate;
                SetHeaders(dgvSlipByDate,
                    new[] { "Ngay", "TongPhieu", "HoanThanh", "ChuaHoanThanh" },
                    new[] { "Ngày", "Tổng phiếu", "Hoàn thành", "Chưa hoàn thành" });
                if (dgvSlipByDate.Columns.Contains("Ngay"))
                    dgvSlipByDate.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";

                BindChart(chartSlips, dtSlipStatus, "TrangThai", "SoLuong", false);
            }

            if (canLab)
            {
                lblSamplesValue.Text = (lastOverview.TongMau ?? 0).ToString("N0");
                lblResultsValue.Text = (lastOverview.TongKetQua ?? 0).ToString("N0");

                dtTestUsage = ThongKeDAL.GetTestUsageStats(lastFrom, lastTo);
                dgvTestUsage.DataSource = dtTestUsage;
                SetHeaders(dgvTestUsage,
                    new[] { "MaXN", "TenXN", "NhomXN", "SoLuot", "SoPhieu" },
                    new[] { "Mã XN", "Tên xét nghiệm", "Nhóm", "Số lượt", "Số phiếu" });

                dtSampleStatus = ThongKeDAL.GetSampleStatsByStatus(lastFrom, lastTo);
                dgvSampleStatus.DataSource = dtSampleStatus;
                SetHeaders(dgvSampleStatus, new[] { "TrangThai", "SoLuong" }, new[] { "Trạng thái mẫu", "Số lượng" });

                BindChart(chartTests, dtTestUsage, "TenXN", "SoLuot", false);
            }

            if (canRevenue)
            {
                lblInvoicesValue.Text = (lastOverview.TongHoaDon ?? 0).ToString("N0");
                lblRevenueValue.Text = string.Format("{0:N0} (Chờ: {1:N0})",
                    lastOverview.DoanhThuDaThu ?? 0m, lastOverview.TienChoThanhToan ?? 0m);

                dtRevenueSummary = ThongKeDAL.GetRevenueSummary(lastFrom, lastTo);
                dgvRevenueSummary.DataSource = dtRevenueSummary;
                SetHeaders(dgvRevenueSummary,
                    new[] { "TrangThai", "SoHoaDon", "TongTruocGiam", "TongGiamGia", "TongThanhTien" },
                    new[] { "Trạng thái HĐ", "Số HĐ", "Trước giảm", "Giảm giá", "Thành tiền" });
                FormatMoneyCols(dgvRevenueSummary, "TongTruocGiam", "TongGiamGia", "TongThanhTien");

                dtRevenueByDate = ThongKeDAL.GetRevenueByDate(lastFrom, lastTo);
                dgvRevenueByDate.DataSource = dtRevenueByDate;
                SetHeaders(dgvRevenueByDate,
                    new[] { "Ngay", "SoHoaDon", "TongTruocGiam", "TongGiamGia", "ThucThu" },
                    new[] { "Ngày thu", "Số HĐ", "Trước giảm", "Giảm giá", "Thực thu" });
                if (dgvRevenueByDate.Columns.Contains("Ngay"))
                    dgvRevenueByDate.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                FormatMoneyCols(dgvRevenueByDate, "TongTruocGiam", "TongGiamGia", "ThucThu");

                BindChart(chartRevenue, dtRevenueByDate, "Ngay", "ThucThu", true);
            }
        }

        private static void SetHeaders(DataGridView grid, string[] fields, string[] titles)
        {
            for (int i = 0; i < fields.Length; i++)
            {
                if (grid.Columns.Contains(fields[i]))
                {
                    grid.Columns[fields[i]].HeaderText = titles[i];
                    grid.Columns[fields[i]].DisplayIndex = i;
                }
            }
        }

        private static void FormatMoneyCols(DataGridView grid, params string[] cols)
        {
            foreach (string c in cols)
                if (grid.Columns.Contains(c))
                    grid.Columns[c].DefaultCellStyle.Format = "N2";
        }

        private static void BindChart(Chart chart, DataTable table, string xField, string yField, bool formatDateX)
        {
            var series = chart.Series[0];
            series.Points.Clear();
            if (table == null) return;
            foreach (DataRow r in table.Rows)
            {
                string xVal = formatDateX && r[xField] is DateTime dt
                    ? dt.ToString("dd/MM/yyyy")
                    : Convert.ToString(r[xField]);
                decimal yVal = Convert.ToDecimal(r[yField]);
                series.Points.AddXY(xVal, yVal);
            }
        }

        internal List<string> BuildReportLines()
        {
            if (lastOverview == null) LoadAll();
            var user = UserSession.Current;
            var lines = new List<string>
            {
                "BÁO CÁO THỐNG KÊ HOẠT ĐỘNG XÉT NGHIỆM",
                "Khoảng thống kê: " + FormatPeriod(lastFrom, lastTo),
                "Ngày lập báo cáo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                "Người lập: " + (user == null ? "" : user.HoTen + " (" + user.VaiTro + ")"),
                new string('-', 72),
                "I. TỔNG QUAN"
            };

            if (canPatients)
                lines.Add((lastOverview.HasDateFilter ? "Số bệnh nhân có phát sinh phiếu trong kỳ: " : "Tổng số bệnh nhân: ")
                    + (lastOverview.TongBenhNhan ?? 0).ToString("N0"));
            if (canSlips)
                lines.Add(string.Format("Phiếu xét nghiệm: {0:N0} (Hoàn thành: {1:N0}, Chưa hoàn thành: {2:N0})",
                    lastOverview.TongPhieu, lastOverview.TongPhieuHoanThanh, lastOverview.TongPhieuChuaHoanThanh));
            if (canLab)
            {
                lines.Add("Tổng số mẫu xét nghiệm: " + (lastOverview.TongMau ?? 0).ToString("N0"));
                lines.Add("Tổng số kết quả xét nghiệm: " + (lastOverview.TongKetQua ?? 0).ToString("N0"));
            }
            if (canRevenue)
            {
                lines.Add("Tổng số hóa đơn: " + (lastOverview.TongHoaDon ?? 0).ToString("N0"));
                lines.Add(string.Format("Doanh thu thực thu (Đã thanh toán): {0:N2}", lastOverview.DoanhThuDaThu ?? 0m));
                lines.Add(string.Format("Tiền chờ thanh toán (tách riêng): {0:N2}", lastOverview.TienChoThanhToan ?? 0m));
            }

            if (canSlips && dtSlipStatus != null)
            {
                lines.Add(string.Empty);
                lines.Add("II. THỐNG KÊ PHIẾU XÉT NGHIỆM THEO TRẠNG THÁI");
                foreach (DataRow r in dtSlipStatus.Rows)
                    lines.Add(string.Format("- {0}: {1:N0}", r["TrangThai"], r["SoLuong"]));
            }

            if (canLab && dtTestUsage != null && dtSampleStatus != null)
            {
                lines.Add(string.Empty);
                lines.Add("III. THỐNG KÊ LOẠI XÉT NGHIỆM & MẪU");
                foreach (DataRow r in dtTestUsage.Rows)
                    lines.Add(string.Format("- {0} ({1}): {2:N0} lượt / {3:N0} phiếu", r["TenXN"], r["MaXN"], r["SoLuot"], r["SoPhieu"]));
                lines.Add("Mẫu xét nghiệm theo trạng thái:");
                foreach (DataRow r in dtSampleStatus.Rows)
                    lines.Add(string.Format("- {0}: {1:N0}", r["TrangThai"], r["SoLuong"]));
            }

            if (canRevenue && dtRevenueSummary != null)
            {
                lines.Add(string.Empty);
                lines.Add("IV. THỐNG KÊ DOANH THU");
                foreach (DataRow r in dtRevenueSummary.Rows)
                    lines.Add(string.Format("- {0}: {1:N0} HĐ | Trước giảm: {2:N2} | Giảm giá: {3:N2} | Thành tiền: {4:N2}",
                        r["TrangThai"], r["SoHoaDon"], r["TongTruocGiam"], r["TongGiamGia"], r["TongThanhTien"]));
            }

            return lines;
        }

        private static string FormatPeriod(DateTime? from, DateTime? to)
        {
            if (!from.HasValue && !to.HasValue) return "Toàn bộ thời gian";
            if (from.HasValue && to.HasValue) return string.Format("Từ {0:dd/MM/yyyy} đến {1:dd/MM/yyyy}", from.Value, to.Value);
            if (from.HasValue) return string.Format("Từ {0:dd/MM/yyyy}", from.Value);
            return string.Format("Đến {0:dd/MM/yyyy}", to.Value);
        }

        private void PrintReport()
        {
            printLines = BuildReportLines();
            printLineIndex = 0;

            using (var doc = new PrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                doc.DocumentName = "BaoCaoThongKeXetNghiem";
                doc.PrintPage += OnPrintPage;
                preview.Document = doc;
                preview.Width = 850;
                preview.Height = 650;
                preview.ShowDialog(this);
            }
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            using (var titleFont = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (var bodyFont = new Font("Segoe UI", 10F))
            {
                float y = e.MarginBounds.Top;
                float x = e.MarginBounds.Left;
                float lineHeight = bodyFont.GetHeight(e.Graphics) + 4;

                while (printLineIndex < printLines.Count)
                {
                    string line = printLines[printLineIndex];
                    Font f = printLineIndex == 0 ? titleFont : bodyFont;
                    float h = f.GetHeight(e.Graphics) + 6;
                    if (y + h > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    e.Graphics.DrawString(line, f, Brushes.Black, x, y);
                    y += h;
                    printLineIndex++;
                }
                e.HasMorePages = false;
            }
        }

        private void Run(Action work)
        {
            try { work(); }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Thống kê & Báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể tải dữ liệu thống kê. Vui lòng kiểm tra kết nối SQL Server.",
                    "Thống kê & Báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể hoàn tất thống kê. Vui lòng kiểm tra cấu hình và dữ liệu.",
                    "Thống kê & Báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
