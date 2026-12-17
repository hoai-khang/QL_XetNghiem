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
    public partial class frmMauXetNghiem : Form
    {
        private enum Mode { Browse, Add, Edit }
        private Mode mode;
        private MauXetNghiem before;
        private bool hasResults;
        private bool loading;

        public frmMauXetNghiem()
        {
            InitializeComponent();
            tabs.Selecting += (s, e) => { if (mode != Mode.Browse && e.TabPage == tabList) e.Cancel = true; };
            btnAdd.Click += (s, e) => Run(BeginAdd);
            btnEdit.Click += (s, e) => Run(BeginEdit);
            btnSave.Click += (s, e) => Run(Save);
            btnCancel.Click += (s, e) => Run(() => { SetMode(Mode.Browse); SelectSample(); });
            btnDelete.Click += (s, e) => Run(Delete);
            btnRefresh.Click += (s, e) => Run(() => { txtKeyword.Clear(); Reload(); });
            btnFind.Click += (s, e) => Run(() => Reload());
            dgvSamples.CurrentCellChanged += (s, e) => { if (!loading && mode == Mode.Browse) Run(SelectSample); };
            dgvSamples.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) tabs.SelectedTab = tabDetail; };
            cboSlip.SelectedIndexChanged += (s, e) => { if (!loading && mode == Mode.Add) Run(LoadSlipDetails); };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            var user = UserSession.Current;
            if (user == null || (user.VaiTro != "Admin" && user.VaiTro != "XetNghiem"))
            {
                Close();
                return;
            }
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(MauXetNghiemDAL.ValidStatuses);
            SetMode(Mode.Browse);
            Run(() => Reload());
        }

        private void SetMode(Mode next)
        {
            mode = next;
            bool browsing = next == Mode.Browse;
            bool adding = next == Mode.Add;
            bool editing = next == Mode.Edit;

            tabList.Enabled = btnAdd.Enabled = btnRefresh.Enabled = browsing;
            btnSave.Enabled = btnCancel.Enabled = !browsing;

            cboSlip.Enabled = adding;
            cboSampleType.Enabled = adding;
            dtpTime.Enabled = adding || (editing && !hasResults);
            cboEmployee.Enabled = adding || (editing && !hasResults);
            cboStatus.Enabled = editing;
            txtNote.ReadOnly = browsing;

            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            bool browsing = mode == Mode.Browse;
            btnEdit.Enabled = browsing && before != null;
            btnDelete.Enabled = browsing && before != null && !hasResults;
        }

        private void Reload(string selectCode = null)
        {
            loading = true;
            try
            {
                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = MauXetNghiemDAL.ActiveEmployees();

                var table = MauXetNghiemDAL.Search(txtKeyword.Text);
                dgvSamples.DataSource = table;
                string[] hidden = { "MaBN", "MaNVLayMau", "CoKetQua" };
                foreach (string name in hidden)
                    if (dgvSamples.Columns.Contains(name)) dgvSamples.Columns[name].Visible = false;

                string[] fields = { "MaMau", "MaPhieu", "TenBenhNhan", "LoaiMau", "ThoiGianLayMau", "NhanVienLayMau", "TrangThai", "GhiChu" };
                string[] titles = { "Mã mẫu", "Mã phiếu", "Bệnh nhân", "Loại mẫu", "Thời gian lấy", "NV lấy mẫu", "Trạng thái", "Ghi chú" };
                for (int i = 0; i < fields.Length; i++)
                {
                    if (dgvSamples.Columns.Contains(fields[i]))
                    {
                        dgvSamples.Columns[fields[i]].HeaderText = titles[i];
                        dgvSamples.Columns[fields[i]].DisplayIndex = i;
                    }
                }
                if (dgvSamples.Columns.Contains("ThoiGianLayMau"))
                    dgvSamples.Columns["ThoiGianLayMau"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                if (selectCode != null)
                {
                    foreach (DataGridViewRow row in dgvSamples.Rows)
                    {
                        if (Equals(row.Cells["MaMau"].Value, selectCode))
                        {
                            dgvSamples.CurrentCell = row.Cells["MaMau"];
                            break;
                        }
                    }
                }
            }
            finally
            {
                loading = false;
            }
            SelectSample();
        }

        private void SelectSample()
        {
            before = null;
            hasResults = false;
            txtCode.Clear();
            txtNote.Clear();
            cboSlip.DataSource = null;
            cboSampleType.DataSource = null;
            dgvTests.DataSource = null;
            cboEmployee.SelectedIndex = -1;
            cboStatus.SelectedIndex = -1;

            var r = dgvSamples.CurrentRow == null ? null : dgvSamples.CurrentRow.DataBoundItem as DataRowView;
            if (r == null)
            {
                UpdateActionButtons();
                return;
            }

            string maMau = Convert.ToString(r["MaMau"]);
            string maPhieu = Convert.ToString(r["MaPhieu"]);
            string loaiMau = Convert.ToString(r["LoaiMau"]);
            DateTime thoiGian = (DateTime)r["ThoiGianLayMau"];
            string maNV = Convert.ToString(r["MaNVLayMau"]);
            string trangThai = Convert.ToString(r["TrangThai"]);
            string ghiChu = r["GhiChu"] == DBNull.Value ? null : Convert.ToString(r["GhiChu"]);
            hasResults = r["CoKetQua"] != DBNull.Value && Convert.ToBoolean(r["CoKetQua"]);

            txtCode.Text = maMau;
            dtpTime.Value = thoiGian;
            txtNote.Text = ghiChu ?? string.Empty;

            loading = true;
            try
            {
                var slipTable = new DataTable();
                slipTable.Columns.Add("MaPhieu", typeof(string));
                slipTable.Columns.Add("HienThi", typeof(string));
                slipTable.Rows.Add(maPhieu, maPhieu + " - " + Convert.ToString(r["TenBenhNhan"]));
                cboSlip.DisplayMember = "HienThi";
                cboSlip.ValueMember = "MaPhieu";
                cboSlip.DataSource = slipTable;
                cboSlip.SelectedIndex = 0;

                var typeTable = new DataTable();
                typeTable.Columns.Add("LoaiMau", typeof(string));
                typeTable.Rows.Add(loaiMau);
                cboSampleType.DisplayMember = "LoaiMau";
                cboSampleType.ValueMember = "LoaiMau";
                cboSampleType.DataSource = typeTable;
                cboSampleType.SelectedIndex = 0;

                cboEmployee.SelectedValue = maNV;
                cboStatus.SelectedItem = trangThai;
            }
            finally
            {
                loading = false;
            }

            BindTests(maPhieu);
            before = new MauXetNghiem
            {
                MaMau = maMau,
                MaPhieu = maPhieu,
                LoaiMau = loaiMau,
                ThoiGianLayMau = thoiGian,
                MaNVLayMau = maNV,
                TrangThai = trangThai,
                GhiChu = ghiChu
            };
            UpdateActionButtons();
        }

        private void BindTests(string maPhieu)
        {
            var tests = MauXetNghiemDAL.TestsForSlip(maPhieu);
            dgvTests.DataSource = tests;
            string[] fields = { "MaXN", "TenXN", "NhomXN", "LoaiMau" };
            string[] titles = { "Mã XN", "Tên xét nghiệm", "Nhóm", "Loại mẫu" };
            for (int i = 0; i < fields.Length; i++)
                if (dgvTests.Columns.Contains(fields[i]))
                    dgvTests.Columns[fields[i]].HeaderText = titles[i];
        }

        private void LoadSlipDetails()
        {
            string maPhieu = cboSlip.SelectedValue as string;
            if (string.IsNullOrEmpty(maPhieu))
            {
                cboSampleType.DataSource = null;
                dgvTests.DataSource = null;
                return;
            }
            cboSampleType.DisplayMember = "LoaiMau";
            cboSampleType.ValueMember = "LoaiMau";
            cboSampleType.DataSource = MauXetNghiemDAL.SampleTypesForSlip(maPhieu);
            BindTests(maPhieu);
        }

        private void BeginAdd()
        {
            var eligible = MauXetNghiemDAL.EligibleSlips();
            if (eligible.Rows.Count == 0)
                throw new InvalidOperationException("Hiện không có phiếu xét nghiệm nào đủ điều kiện lấy mẫu.");

            loading = true;
            try
            {
                before = null;
                hasResults = false;
                txtCode.Clear();
                txtNote.Clear();
                dtpTime.Value = DateTime.Now;
                cboStatus.SelectedItem = MauXetNghiemDAL.DaLay;

                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = MauXetNghiemDAL.ActiveEmployees();
                if (UserSession.Current != null)
                    cboEmployee.SelectedValue = UserSession.Current.MaNV;

                cboSlip.DisplayMember = "HienThi";
                cboSlip.ValueMember = "MaPhieu";
                cboSlip.DataSource = eligible;
                cboSlip.SelectedIndex = 0;
            }
            finally
            {
                loading = false;
            }

            LoadSlipDetails();
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Add);
        }

        private void BeginEdit()
        {
            if (before == null)
                throw new InvalidOperationException("Vui lòng chọn mẫu xét nghiệm cần sửa.");
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Edit);
        }

        private void Save()
        {
            string maNV = cboEmployee.SelectedValue as string;
            string trangThai = cboStatus.SelectedItem as string;
            string ghiChu = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            if (mode == Mode.Add)
            {
                var sample = new MauXetNghiem
                {
                    MaPhieu = cboSlip.SelectedValue as string,
                    LoaiMau = cboSampleType.SelectedValue as string,
                    ThoiGianLayMau = dtpTime.Value,
                    MaNVLayMau = maNV,
                    TrangThai = MauXetNghiemDAL.DaLay,
                    GhiChu = ghiChu
                };
                string ma = MauXetNghiemDAL.Create(sample);
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(ma);
                MessageBox.Show(this, "Đã tạo mẫu xét nghiệm " + ma + ".", "Mẫu xét nghiệm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mode == Mode.Edit)
            {
                var sample = new MauXetNghiem
                {
                    MaMau = before.MaMau,
                    MaPhieu = before.MaPhieu,
                    LoaiMau = before.LoaiMau,
                    ThoiGianLayMau = hasResults ? before.ThoiGianLayMau : dtpTime.Value,
                    MaNVLayMau = hasResults ? before.MaNVLayMau : maNV,
                    TrangThai = trangThai,
                    GhiChu = ghiChu
                };
                MauXetNghiemDAL.Update(sample, before);
                string ma = before.MaMau;
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(ma);
                MessageBox.Show(this, "Đã cập nhật mẫu xét nghiệm " + ma + ".", "Mẫu xét nghiệm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Delete()
        {
            if (before == null)
                throw new InvalidOperationException("Vui lòng chọn mẫu xét nghiệm cần xóa.");
            string ma = before.MaMau;
            if (MessageBox.Show(this, "Bạn có chắc muốn xóa mẫu " + ma + " không?", "Xóa mẫu xét nghiệm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            MauXetNghiemDAL.Delete(ma);
            Reload();
            MessageBox.Show(this, "Đã xóa mẫu xét nghiệm " + ma + ".", "Mẫu xét nghiệm",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Run(Action work)
        {
            try { work(); }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Mẫu xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                string message;
                switch (ex.Number)
                {
                    case 2627: message = "Mã mẫu xét nghiệm đã tồn tại."; break;
                    case 547: message = "Không thể xóa hoặc cập nhật mẫu do ràng buộc dữ liệu liên quan."; break;
                    default: message = "Không thể hoàn tất thao tác. Vui lòng kiểm tra kết nối SQL Server và tải lại danh sách."; break;
                }
                MessageBox.Show(this, message, "Mẫu xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể hoàn tất thao tác. Vui lòng kiểm tra cấu hình và dữ liệu.",
                    "Mẫu xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
