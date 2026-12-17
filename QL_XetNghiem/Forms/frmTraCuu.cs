using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmTraCuu : Form
    {
        private bool canPatients, canSlips, canSamples, canResults, canInvoices;

        public frmTraCuu()
        {
            InitializeComponent();

            btnPatientSearch.Click += (s, e) => Run(LoadPatients);
            btnPatientRefresh.Click += (s, e) => Run(() => { txtPatientKey.Clear(); LoadPatients(); });
            btnPatientDetail.Click += (s, e) => Run(() => ShowRowDetail(dgvPatients, "Chi tiết bệnh nhân", canPatients));
            dgvPatients.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Run(() => ShowRowDetail(dgvPatients, "Chi tiết bệnh nhân", canPatients)); };

            btnSlipSearch.Click += (s, e) => Run(LoadSlips);
            btnSlipRefresh.Click += (s, e) => Run(() =>
            {
                txtSlipKey.Clear();
                cboSlipStatus.SelectedIndex = 0;
                dtpSlipFrom.Checked = false;
                dtpSlipTo.Checked = false;
                LoadSlips();
            });
            btnSlipDetail.Click += (s, e) => Run(ShowSlipDetail);
            dgvSlips.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Run(ShowSlipDetail); };

            btnSampleSearch.Click += (s, e) => Run(LoadSamples);
            btnSampleRefresh.Click += (s, e) => Run(() =>
            {
                txtSampleKey.Clear();
                cboSampleStatus.SelectedIndex = 0;
                LoadSamples();
            });
            btnSampleDetail.Click += (s, e) => Run(() => ShowRowDetail(dgvSamples, "Chi tiết mẫu xét nghiệm", canSamples));
            dgvSamples.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Run(() => ShowRowDetail(dgvSamples, "Chi tiết mẫu xét nghiệm", canSamples)); };

            btnResultSearch.Click += (s, e) => Run(LoadResults);
            btnResultRefresh.Click += (s, e) => Run(() => { txtResultKey.Clear(); LoadResults(); });
            btnResultDetail.Click += (s, e) => Run(() => ShowRowDetail(dgvResults, "Chi tiết kết quả xét nghiệm", canResults));
            dgvResults.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Run(() => ShowRowDetail(dgvResults, "Chi tiết kết quả xét nghiệm", canResults)); };

            btnInvoiceSearch.Click += (s, e) => Run(LoadInvoices);
            btnInvoiceRefresh.Click += (s, e) => Run(() =>
            {
                txtInvoiceKey.Clear();
                cboInvoiceStatus.SelectedIndex = 0;
                LoadInvoices();
            });
            btnInvoiceDetail.Click += (s, e) => Run(() => ShowRowDetail(dgvInvoices, "Chi tiết hóa đơn", canInvoices));
            dgvInvoices.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Run(() => ShowRowDetail(dgvInvoices, "Chi tiết hóa đơn", canInvoices)); };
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

            ApplyRoleTabs(user.VaiTro);
            InitFilters();

            Run(() =>
            {
                if (canPatients) LoadPatients();
                if (canSlips) LoadSlips();
                if (canSamples) LoadSamples();
                if (canResults) LoadResults();
                if (canInvoices) LoadInvoices();
            });
        }

        private void ApplyRoleTabs(string role)
        {
            bool admin = role == "Admin";
            bool reception = role == "TiepNhan";
            bool lab = role == "XetNghiem";

            canPatients = admin || reception;
            canSlips = admin || reception || lab;
            canSamples = admin || lab;
            canResults = admin || lab;
            canInvoices = admin || reception;

            tabs.TabPages.Clear();
            if (canPatients) tabs.TabPages.Add(tabPatients);
            if (canSlips) tabs.TabPages.Add(tabSlips);
            if (canSamples) tabs.TabPages.Add(tabSamples);
            if (canResults) tabs.TabPages.Add(tabResults);
            if (canInvoices) tabs.TabPages.Add(tabInvoices);
        }

        private void InitFilters()
        {
            cboSlipStatus.Items.Clear();
            cboSlipStatus.Items.Add("Tất cả");
            cboSlipStatus.Items.AddRange(TraCuuDAL.SlipStatuses);
            cboSlipStatus.SelectedIndex = 0;

            cboSampleStatus.Items.Clear();
            cboSampleStatus.Items.Add("Tất cả");
            cboSampleStatus.Items.AddRange(TraCuuDAL.SampleStatuses);
            cboSampleStatus.SelectedIndex = 0;

            cboInvoiceStatus.Items.Clear();
            cboInvoiceStatus.Items.Add("Tất cả");
            cboInvoiceStatus.Items.AddRange(TraCuuDAL.InvoiceStatuses);
            cboInvoiceStatus.SelectedIndex = 0;
        }

        private static string SelectedStatus(ComboBox combo)
        {
            return combo.SelectedIndex <= 0 ? null : combo.SelectedItem as string;
        }

        private void LoadPatients()
        {
            var table = TraCuuDAL.SearchPatients(txtPatientKey.Text);
            dgvPatients.DataSource = table;
            SetHeaders(dgvPatients,
                new[] { "MaBN", "HoTen", "NgaySinh", "GioiTinh", "SDT", "DiaChi", "CCCD", "GhiChu" },
                new[] { "Mã BN", "Họ tên", "Ngày sinh", "Giới tính", "Số điện thoại", "Địa chỉ", "CCCD", "Ghi chú" });
            if (dgvPatients.Columns.Contains("NgaySinh"))
                dgvPatients.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void LoadSlips()
        {
            DateTime? from = dtpSlipFrom.Checked ? dtpSlipFrom.Value.Date : (DateTime?)null;
            DateTime? to = dtpSlipTo.Checked ? dtpSlipTo.Value.Date : (DateTime?)null;
            var table = TraCuuDAL.SearchSlips(txtSlipKey.Text, SelectedStatus(cboSlipStatus), from, to);
            dgvSlips.DataSource = table;
            if (dgvSlips.Columns.Contains("MaNVLap")) dgvSlips.Columns["MaNVLap"].Visible = false;
            SetHeaders(dgvSlips,
                new[] { "MaPhieu", "NgayLap", "MaBN", "TenBenhNhan", "NguoiLap", "TrangThai", "GhiChu" },
                new[] { "Mã phiếu", "Ngày lập", "Mã BN", "Bệnh nhân", "Người lập", "Trạng thái", "Ghi chú" });
            if (dgvSlips.Columns.Contains("NgayLap"))
                dgvSlips.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void LoadSamples()
        {
            var table = TraCuuDAL.SearchSamples(txtSampleKey.Text, SelectedStatus(cboSampleStatus));
            dgvSamples.DataSource = table;
            if (dgvSamples.Columns.Contains("MaBN")) dgvSamples.Columns["MaBN"].Visible = false;
            if (dgvSamples.Columns.Contains("MaNVLayMau")) dgvSamples.Columns["MaNVLayMau"].Visible = false;
            SetHeaders(dgvSamples,
                new[] { "MaMau", "MaPhieu", "TenBenhNhan", "LoaiMau", "ThoiGianLayMau", "NhanVienLayMau", "TrangThai", "GhiChu" },
                new[] { "Mã mẫu", "Mã phiếu", "Bệnh nhân", "Loại mẫu", "Thời gian lấy", "NV lấy mẫu", "Trạng thái", "Ghi chú" });
            if (dgvSamples.Columns.Contains("ThoiGianLayMau"))
                dgvSamples.Columns["ThoiGianLayMau"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void LoadResults()
        {
            var table = TraCuuDAL.SearchResults(txtResultKey.Text);
            dgvResults.DataSource = table;
            if (dgvResults.Columns.Contains("MaBN")) dgvResults.Columns["MaBN"].Visible = false;
            if (dgvResults.Columns.Contains("MaNVThucHien")) dgvResults.Columns["MaNVThucHien"].Visible = false;
            SetHeaders(dgvResults,
                new[] { "MaKQ", "MaPhieu", "TenBenhNhan", "MaMau", "LoaiMau", "MaXN", "TenXN", "KetQua", "DonVi", "GiaTriThamChieu", "NhanVienThucHien", "NgayThucHien", "GhiChu" },
                new[] { "Mã KQ", "Mã phiếu", "Bệnh nhân", "Mã mẫu", "Loại mẫu", "Mã XN", "Xét nghiệm", "Kết quả", "Đơn vị", "Tham chiếu", "NV thực hiện", "Ngày thực hiện", "Ghi chú" });
            if (dgvResults.Columns.Contains("NgayThucHien"))
                dgvResults.Columns["NgayThucHien"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void LoadInvoices()
        {
            var table = TraCuuDAL.SearchInvoices(txtInvoiceKey.Text, SelectedStatus(cboInvoiceStatus));
            dgvInvoices.DataSource = table;
            if (dgvInvoices.Columns.Contains("MaNVThu")) dgvInvoices.Columns["MaNVThu"].Visible = false;
            SetHeaders(dgvInvoices,
                new[] { "MaHD", "MaPhieu", "MaBN", "TenBenhNhan", "TongTien", "GiamGia", "ThanhTien", "TrangThai", "PhuongThucThanhToan", "NhanVienThu", "NgayThanhToan" },
                new[] { "Mã HĐ", "Mã phiếu", "Mã BN", "Bệnh nhân", "Tổng tiền", "Giảm giá", "Thành tiền", "Trạng thái", "Phương thức", "NV thu", "Ngày thanh toán" });
            foreach (string col in new[] { "TongTien", "GiamGia", "ThanhTien" })
                if (dgvInvoices.Columns.Contains(col))
                    dgvInvoices.Columns[col].DefaultCellStyle.Format = "N2";
            if (dgvInvoices.Columns.Contains("NgayThanhToan"))
                dgvInvoices.Columns["NgayThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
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

        private void ShowRowDetail(DataGridView grid, string title, bool allowed)
        {
            if (!allowed)
                throw new InvalidOperationException("Bạn không có quyền xem chi tiết dữ liệu này.");
            if (grid.CurrentRow == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một dòng để xem chi tiết.", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var sb = new StringBuilder();
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                object val = grid.CurrentRow.Cells[col.Name].Value;
                string formatted = FormatCell(val, col.DefaultCellStyle.Format);
                sb.AppendLine(col.HeaderText + ": " + formatted);
            }
            MessageBox.Show(this, sb.ToString().TrimEnd(), title,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowSlipDetail()
        {
            if (!canSlips)
                throw new InvalidOperationException("Bạn không có quyền xem chi tiết phiếu xét nghiệm.");
            var rowView = dgvSlips.CurrentRow == null ? null : dgvSlips.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một phiếu xét nghiệm để xem chi tiết.", "Chi tiết phiếu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maPhieu = Convert.ToString(rowView["MaPhieu"]);
            var details = TraCuuDAL.GetSlipDetails(maPhieu);

            using (var dlg = new Form())
            {
                dlg.Text = "Chi tiết phiếu " + maPhieu;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Size = new Size(720, 420);
                dlg.Font = new Font("Segoe UI", 9.5F);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var info = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 84,
                    Padding = new Padding(10, 8, 10, 8),
                    Text = string.Format("Mã phiếu: {0}    •    Ngày lập: {1:dd/MM/yyyy HH:mm}\r\nBệnh nhân: {2} - {3}\r\nNgười lập: {4}    •    Trạng thái: {5}\r\nGhi chú: {6}",
                        maPhieu, rowView["NgayLap"], rowView["MaBN"], rowView["TenBenhNhan"],
                        rowView["NguoiLap"], rowView["TrangThai"],
                        rowView["GhiChu"] == DBNull.Value ? "(Không có)" : Convert.ToString(rowView["GhiChu"]))
                };

                var grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    MultiSelect = false,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    BackgroundColor = Color.White,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                    DataSource = details
                };
                SetHeaders(grid,
                    new[] { "MaXN", "TenXN", "NhomXN", "LoaiMau", "SoLuong", "DonGia", "ThanhTien" },
                    new[] { "Mã XN", "Tên xét nghiệm", "Nhóm", "Loại mẫu", "Số lượng", "Đơn giá", "Thành tiền" });
                if (grid.Columns.Contains("DonGia")) grid.Columns["DonGia"].DefaultCellStyle.Format = "N2";
                if (grid.Columns.Contains("ThanhTien")) grid.Columns["ThanhTien"].DefaultCellStyle.Format = "N2";

                dlg.Controls.Add(grid);
                dlg.Controls.Add(info);
                dlg.ShowDialog(this);
            }
        }

        private static string FormatCell(object value, string format)
        {
            if (value == null || value == DBNull.Value) return "(Trống)";
            if (value is DateTime dt) return dt.ToString(string.IsNullOrEmpty(format) ? "dd/MM/yyyy HH:mm" : format);
            if (value is decimal dec) return dec.ToString(string.IsNullOrEmpty(format) ? "N2" : format);
            return Convert.ToString(value);
        }

        private void Run(Action work)
        {
            try { work(); }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Tra cứu tổng hợp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể truy vấn dữ liệu. Vui lòng kiểm tra kết nối SQL Server.",
                    "Tra cứu tổng hợp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể hoàn tất tra cứu. Vui lòng kiểm tra cấu hình và dữ liệu.",
                    "Tra cứu tổng hợp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
