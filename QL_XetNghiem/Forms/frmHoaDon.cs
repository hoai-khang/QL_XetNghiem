using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmHoaDon : Form
    {
        private enum Mode { Browse, Create, EditDiscount, Pay }
        private Mode mode;
        private HoaDon before;
        private bool canEditSelected;
        private bool loading;
        private decimal currentTotal;

        public frmHoaDon()
        {
            InitializeComponent();
            tabs.Selecting += (s, e) => { if (mode != Mode.Browse && e.TabPage == tabList) e.Cancel = true; };
            btnCreate.Click += (s, e) => Run(BeginCreate);
            btnEditDiscount.Click += (s, e) => Run(BeginEditDiscount);
            btnPay.Click += (s, e) => Run(BeginPay);
            btnSave.Click += (s, e) => Run(Save);
            btnCancel.Click += (s, e) => Run(() => { SetMode(Mode.Browse); SelectInvoice(); });
            btnDelete.Click += (s, e) => Run(Delete);
            btnRefresh.Click += (s, e) => Run(() => { txtKeyword.Clear(); Reload(); });
            btnFind.Click += (s, e) => Run(() => Reload());
            dgvInvoices.CurrentCellChanged += (s, e) => { if (!loading && mode == Mode.Browse) Run(SelectInvoice); };
            dgvInvoices.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) tabs.SelectedTab = tabDetail; };
            cboSlip.SelectedIndexChanged += (s, e) => { if (!loading && mode == Mode.Create) Run(LoadSelectedSlip); };
            txtDiscount.TextChanged += (s, e) => { if (!loading && (mode == Mode.Create || mode == Mode.EditDiscount)) UpdateNetPreview(); };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            var user = UserSession.Current;
            if (user == null || (user.VaiTro != "Admin" && user.VaiTro != "TiepNhan"))
            {
                Close();
                return;
            }
            cboMethod.Items.Clear();
            cboMethod.Items.AddRange(HoaDonDAL.PaymentMethods);
            SetMode(Mode.Browse);
            Run(() => Reload());
        }

        private void SetMode(Mode next)
        {
            mode = next;
            bool browsing = next == Mode.Browse;
            bool creating = next == Mode.Create;
            bool editingDiscount = next == Mode.EditDiscount;
            bool paying = next == Mode.Pay;

            tabList.Enabled = btnCreate.Enabled = btnRefresh.Enabled = browsing;
            btnSave.Enabled = btnCancel.Enabled = !browsing;

            cboSlip.Enabled = creating;
            txtDiscount.ReadOnly = !(creating || editingDiscount);
            cboMethod.Enabled = paying;
            cboEmployee.Enabled = paying;
            dtpPayDate.Enabled = paying;

            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            bool allow = mode == Mode.Browse && before != null && canEditSelected;
            btnEditDiscount.Enabled = allow;
            btnPay.Enabled = allow;
            btnDelete.Enabled = allow;
        }

        private void Reload(string selectCode = null)
        {
            loading = true;
            try
            {
                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = HoaDonDAL.ActiveEmployees();

                var table = HoaDonDAL.Search(txtKeyword.Text);
                dgvInvoices.DataSource = table;
                string[] hidden = { "MaBN", "MaNVThu", "CoTheSua" };
                foreach (string name in hidden)
                    if (dgvInvoices.Columns.Contains(name)) dgvInvoices.Columns[name].Visible = false;

                string[] fields = { "MaHD", "MaPhieu", "TenBenhNhan", "TongTien", "GiamGia", "ThanhTien", "TrangThai", "PhuongThucThanhToan", "NhanVienThu", "NgayThanhToan", "TrangThaiPhieu" };
                string[] titles = { "Mã HĐ", "Mã phiếu", "Bệnh nhân", "Tổng tiền", "Giảm giá", "Thành tiền", "Trạng thái", "Phương thức", "NV thu", "Ngày TT", "TT phiếu" };
                for (int i = 0; i < fields.Length; i++)
                {
                    if (dgvInvoices.Columns.Contains(fields[i]))
                    {
                        dgvInvoices.Columns[fields[i]].HeaderText = titles[i];
                        dgvInvoices.Columns[fields[i]].DisplayIndex = i;
                    }
                }
                foreach (string col in new[] { "TongTien", "GiamGia", "ThanhTien" })
                    if (dgvInvoices.Columns.Contains(col))
                        dgvInvoices.Columns[col].DefaultCellStyle.Format = "N2";
                if (dgvInvoices.Columns.Contains("NgayThanhToan"))
                    dgvInvoices.Columns["NgayThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                if (selectCode != null)
                {
                    foreach (DataGridViewRow row in dgvInvoices.Rows)
                    {
                        if (Equals(row.Cells["MaHD"].Value, selectCode))
                        {
                            dgvInvoices.CurrentCell = row.Cells["MaHD"];
                            break;
                        }
                    }
                }
            }
            finally
            {
                loading = false;
            }
            SelectInvoice();
        }

        private void SelectInvoice()
        {
            before = null;
            canEditSelected = false;
            currentTotal = 0m;
            txtCode.Clear();
            txtStatus.Clear();
            txtTotal.Clear();
            txtDiscount.Clear();
            txtNet.Clear();
            cboSlip.DataSource = null;
            dgvDetails.DataSource = null;
            cboMethod.SelectedIndex = -1;
            cboEmployee.SelectedIndex = -1;
            dtpPayDate.Checked = false;

            var r = dgvInvoices.CurrentRow == null ? null : dgvInvoices.CurrentRow.DataBoundItem as DataRowView;
            if (r == null)
            {
                UpdateActionButtons();
                return;
            }

            string maHD = Convert.ToString(r["MaHD"]);
            string maPhieu = Convert.ToString(r["MaPhieu"]);
            string tenBN = Convert.ToString(r["TenBenhNhan"]);
            decimal tong = (decimal)r["TongTien"];
            decimal giam = (decimal)r["GiamGia"];
            decimal thanh = (decimal)r["ThanhTien"];
            string status = Convert.ToString(r["TrangThai"]);
            string method = r["PhuongThucThanhToan"] == DBNull.Value ? null : Convert.ToString(r["PhuongThucThanhToan"]);
            string maNV = r["MaNVThu"] == DBNull.Value ? null : Convert.ToString(r["MaNVThu"]);
            DateTime? payDate = r["NgayThanhToan"] == DBNull.Value ? (DateTime?)null : (DateTime)r["NgayThanhToan"];
            canEditSelected = r["CoTheSua"] != DBNull.Value && Convert.ToBoolean(r["CoTheSua"]);

            currentTotal = tong;
            loading = true;
            try
            {
                txtCode.Text = maHD;
                txtStatus.Text = status;
                txtTotal.Text = tong.ToString("N2");
                txtDiscount.Text = giam.ToString("0.00", CultureInfo.CurrentCulture);
                txtNet.Text = thanh.ToString("N2");

                var slipTable = new DataTable();
                slipTable.Columns.Add("MaPhieu", typeof(string));
                slipTable.Columns.Add("HienThi", typeof(string));
                slipTable.Rows.Add(maPhieu, maPhieu + " - " + tenBN + " (" + Convert.ToString(r["TrangThaiPhieu"]) + ")");
                cboSlip.DisplayMember = "HienThi";
                cboSlip.ValueMember = "MaPhieu";
                cboSlip.DataSource = slipTable;
                cboSlip.SelectedIndex = 0;

                cboMethod.SelectedItem = method;
                if (maNV != null) cboEmployee.SelectedValue = maNV;
                if (payDate.HasValue)
                {
                    dtpPayDate.Value = payDate.Value;
                    dtpPayDate.Checked = true;
                }
            }
            finally
            {
                loading = false;
            }

            BindDetails(maPhieu);
            before = new HoaDon
            {
                MaHD = maHD,
                MaPhieu = maPhieu,
                TongTien = tong,
                GiamGia = giam,
                PhuongThucThanhToan = method,
                MaNVThu = maNV,
                NgayThanhToan = payDate,
                TrangThai = status
            };
            UpdateActionButtons();
        }

        private void BindDetails(string maPhieu)
        {
            var details = HoaDonDAL.SlipDetails(maPhieu);
            dgvDetails.DataSource = details;
            string[] fields = { "MaXN", "TenXN", "NhomXN", "SoLuong", "DonGia", "ThanhTien" };
            string[] titles = { "Mã XN", "Tên xét nghiệm", "Nhóm", "Số lượng", "Đơn giá", "Thành tiền" };
            for (int i = 0; i < fields.Length; i++)
                if (dgvDetails.Columns.Contains(fields[i]))
                    dgvDetails.Columns[fields[i]].HeaderText = titles[i];
            foreach (string col in new[] { "DonGia", "ThanhTien" })
                if (dgvDetails.Columns.Contains(col))
                    dgvDetails.Columns[col].DefaultCellStyle.Format = "N2";
        }

        private void LoadSelectedSlip()
        {
            var r = cboSlip.SelectedItem as DataRowView;
            if (r == null)
            {
                currentTotal = 0m;
                txtTotal.Clear();
                txtNet.Clear();
                dgvDetails.DataSource = null;
                return;
            }
            currentTotal = (decimal)r["TongTien"];
            txtTotal.Text = currentTotal.ToString("N2");
            BindDetails(Convert.ToString(r["MaPhieu"]));
            UpdateNetPreview();
        }

        private void UpdateNetPreview()
        {
            decimal giam;
            if (!TryParseDiscount(out giam) || giam > currentTotal)
            {
                txtNet.Text = string.Empty;
                return;
            }
            txtNet.Text = checked(currentTotal - giam).ToString("N2");
        }

        private bool TryParseDiscount(out decimal giamGia)
        {
            string raw = txtDiscount.Text.Trim();
            if (raw.Length == 0)
            {
                giamGia = 0m;
                return true;
            }
            if (!decimal.TryParse(raw, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign,
                CultureInfo.CurrentCulture, out giamGia))
                return false;
            return giamGia >= 0 && decimal.Round(giamGia, 2) == giamGia;
        }

        private void BeginCreate()
        {
            var eligible = HoaDonDAL.EligibleSlips();
            if (eligible.Rows.Count == 0)
                throw new InvalidOperationException("Hiện không có phiếu xét nghiệm nào đủ điều kiện tạo hóa đơn (phải Hoàn thành hoặc Đã trả kết quả và chưa có hóa đơn).");

            loading = true;
            try
            {
                before = null;
                canEditSelected = false;
                txtCode.Clear();
                txtStatus.Text = HoaDonDAL.ChoThanhToan;
                txtDiscount.Text = "0.00";
                cboMethod.SelectedIndex = -1;
                cboEmployee.SelectedIndex = -1;
                dtpPayDate.Checked = false;

                cboSlip.DisplayMember = "HienThi";
                cboSlip.ValueMember = "MaPhieu";
                cboSlip.DataSource = eligible;
                cboSlip.SelectedIndex = 0;
            }
            finally
            {
                loading = false;
            }

            LoadSelectedSlip();
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Create);
            txtDiscount.Focus();
        }

        private void BeginEditDiscount()
        {
            if (before == null || !canEditSelected)
                throw new InvalidOperationException("Không thể sửa giảm giá của hóa đơn đã thanh toán.");
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.EditDiscount);
            txtDiscount.Focus();
            txtDiscount.SelectAll();
        }

        private void BeginPay()
        {
            if (before == null || !canEditSelected)
                throw new InvalidOperationException("Hóa đơn này đã thanh toán hoặc không hợp lệ.");

            loading = true;
            try
            {
                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = HoaDonDAL.ActiveEmployees();
                if (UserSession.Current != null)
                    cboEmployee.SelectedValue = UserSession.Current.MaNV;
                cboMethod.SelectedIndex = 0;
                dtpPayDate.Value = DateTime.Now;
                dtpPayDate.Checked = true;
            }
            finally
            {
                loading = false;
            }

            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Pay);
            cboMethod.Focus();
        }

        private void Save()
        {
            if (mode == Mode.Create)
            {
                decimal giamGia;
                if (!TryParseDiscount(out giamGia))
                    throw new InvalidOperationException("Giảm giá phải là số không âm và tối đa 2 chữ số thập phân.");
                string maPhieu = cboSlip.SelectedValue as string;
                string maHD = HoaDonDAL.Create(maPhieu, giamGia);
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(maHD);
                MessageBox.Show(this, "Đã tạo hóa đơn " + maHD + ".", "Hóa đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mode == Mode.EditDiscount)
            {
                decimal giamGia;
                if (!TryParseDiscount(out giamGia))
                    throw new InvalidOperationException("Giảm giá phải là số không âm và tối đa 2 chữ số thập phân.");
                string maHD = before.MaHD;
                HoaDonDAL.UpdateDiscount(maHD, giamGia, before.GiamGia);
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(maHD);
                MessageBox.Show(this, "Đã cập nhật giảm giá cho hóa đơn " + maHD + ".", "Hóa đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mode == Mode.Pay)
            {
                string maHD = before.MaHD;
                string phuongThuc = cboMethod.SelectedItem as string;
                string maNV = cboEmployee.SelectedValue as string;
                if (!dtpPayDate.Checked)
                    throw new InvalidOperationException("Vui lòng chọn ngày thanh toán.");
                HoaDonDAL.Pay(maHD, phuongThuc, maNV, dtpPayDate.Value, before.GiamGia);
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(maHD);
                MessageBox.Show(this, "Đã thanh toán hóa đơn " + maHD + ".", "Hóa đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Delete()
        {
            if (before == null || !canEditSelected)
                throw new InvalidOperationException("Không thể xóa hóa đơn đã thanh toán.");
            string maHD = before.MaHD;
            if (MessageBox.Show(this, "Bạn có chắc muốn xóa hóa đơn " + maHD + " không?", "Xóa hóa đơn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            HoaDonDAL.Delete(maHD);
            Reload();
            MessageBox.Show(this, "Đã xóa hóa đơn " + maHD + ".", "Hóa đơn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Run(Action work)
        {
            try { work(); }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show(this, "Giá trị tiền vượt quá giới hạn cho phép.", "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                string message;
                switch (ex.Number)
                {
                    case 2627: message = "Phiếu xét nghiệm này đã có hóa đơn hoặc mã hóa đơn bị trùng."; break;
                    case 547: message = "Dữ liệu hóa đơn không hợp lệ hoặc vi phạm ràng buộc thanh toán."; break;
                    default: message = "Không thể hoàn tất thao tác. Vui lòng kiểm tra kết nối SQL Server và tải lại danh sách."; break;
                }
                MessageBox.Show(this, message, "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể hoàn tất thao tác. Vui lòng kiểm tra cấu hình và dữ liệu.",
                    "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
