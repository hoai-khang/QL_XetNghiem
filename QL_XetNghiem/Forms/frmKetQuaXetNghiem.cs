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
    public partial class frmKetQuaXetNghiem : Form
    {
        private enum Mode { Browse, Add, Edit }
        private Mode mode;
        private KetQuaXetNghiem before;
        private bool canEditSelected;
        private bool loading;

        public frmKetQuaXetNghiem()
        {
            InitializeComponent();
            tabs.Selecting += (s, e) => { if (mode != Mode.Browse && e.TabPage == tabList) e.Cancel = true; };
            btnAdd.Click += (s, e) => Run(BeginAdd);
            btnEdit.Click += (s, e) => Run(BeginEdit);
            btnSave.Click += (s, e) => Run(Save);
            btnCancel.Click += (s, e) => Run(() => { SetMode(Mode.Browse); SelectResult(); });
            btnDelete.Click += (s, e) => Run(Delete);
            btnRefresh.Click += (s, e) => Run(() => { txtKeyword.Clear(); Reload(); });
            btnFind.Click += (s, e) => Run(() => Reload());
            dgvResults.CurrentCellChanged += (s, e) => { if (!loading && mode == Mode.Browse) Run(SelectResult); };
            dgvResults.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) tabs.SelectedTab = tabDetail; };
            cboSample.SelectedIndexChanged += (s, e) => { if (!loading && mode == Mode.Add) Run(LoadPendingTests); };
            cboTest.SelectedIndexChanged += (s, e) => { if (!loading && mode == Mode.Add) ApplyTestSnapshot(); };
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
            SetMode(Mode.Browse);
            Run(() => Reload());
        }

        private void SetMode(Mode next)
        {
            mode = next;
            bool browsing = next == Mode.Browse;
            bool adding = next == Mode.Add;

            tabList.Enabled = btnAdd.Enabled = btnRefresh.Enabled = browsing;
            btnSave.Enabled = btnCancel.Enabled = !browsing;

            cboSample.Enabled = adding;
            cboTest.Enabled = adding;
            txtResult.ReadOnly = browsing;
            txtUnit.ReadOnly = browsing;
            txtRef.ReadOnly = browsing;
            txtNote.ReadOnly = browsing;
            cboEmployee.Enabled = !browsing;
            dtpDate.Enabled = !browsing;

            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            bool allow = mode == Mode.Browse && before != null && canEditSelected;
            btnEdit.Enabled = allow;
            btnDelete.Enabled = allow;
        }

        private void Reload(string selectCode = null)
        {
            loading = true;
            try
            {
                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = KetQuaXetNghiemDAL.ActiveEmployees();

                var table = KetQuaXetNghiemDAL.Search(txtKeyword.Text);
                dgvResults.DataSource = table;
                string[] hidden = { "MaBN", "MaXN", "MaNVThucHien", "CoTheSua" };
                foreach (string name in hidden)
                    if (dgvResults.Columns.Contains(name)) dgvResults.Columns[name].Visible = false;

                string[] fields = { "MaKQ", "MaPhieu", "TenBenhNhan", "MaMau", "LoaiMau", "TenXN", "KetQua", "DonVi", "GiaTriThamChieu", "NhanVienThucHien", "NgayThucHien", "TrangThaiPhieu", "GhiChu" };
                string[] titles = { "Mã KQ", "Mã phiếu", "Bệnh nhân", "Mã mẫu", "Loại mẫu", "Xét nghiệm", "Kết quả", "Đơn vị", "Tham chiếu", "NV thực hiện", "Ngày thực hiện", "TT phiếu", "Ghi chú" };
                for (int i = 0; i < fields.Length; i++)
                {
                    if (dgvResults.Columns.Contains(fields[i]))
                    {
                        dgvResults.Columns[fields[i]].HeaderText = titles[i];
                        dgvResults.Columns[fields[i]].DisplayIndex = i;
                    }
                }
                if (dgvResults.Columns.Contains("NgayThucHien"))
                    dgvResults.Columns["NgayThucHien"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                if (selectCode != null)
                {
                    foreach (DataGridViewRow row in dgvResults.Rows)
                    {
                        if (Equals(row.Cells["MaKQ"].Value, selectCode))
                        {
                            dgvResults.CurrentCell = row.Cells["MaKQ"];
                            break;
                        }
                    }
                }
            }
            finally
            {
                loading = false;
            }
            SelectResult();
        }

        private void SelectResult()
        {
            before = null;
            canEditSelected = false;
            txtCode.Clear();
            txtSlipStatus.Clear();
            txtResult.Clear();
            txtUnit.Clear();
            txtRef.Clear();
            txtNote.Clear();
            lblInfo.Text = string.Empty;
            cboSample.DataSource = null;
            cboTest.DataSource = null;
            cboEmployee.SelectedIndex = -1;

            var r = dgvResults.CurrentRow == null ? null : dgvResults.CurrentRow.DataBoundItem as DataRowView;
            if (r == null)
            {
                UpdateActionButtons();
                return;
            }

            string maKQ = Convert.ToString(r["MaKQ"]);
            string maPhieu = Convert.ToString(r["MaPhieu"]);
            string maXN = Convert.ToString(r["MaXN"]);
            string maMau = Convert.ToString(r["MaMau"]);
            string loaiMau = Convert.ToString(r["LoaiMau"]);
            string tenBN = Convert.ToString(r["TenBenhNhan"]);
            string tenXN = Convert.ToString(r["TenXN"]);
            string ketQua = Convert.ToString(r["KetQua"]);
            string donVi = r["DonVi"] == DBNull.Value ? null : Convert.ToString(r["DonVi"]);
            string thamChieu = r["GiaTriThamChieu"] == DBNull.Value ? null : Convert.ToString(r["GiaTriThamChieu"]);
            string maNV = Convert.ToString(r["MaNVThucHien"]);
            DateTime ngay = (DateTime)r["NgayThucHien"];
            string ghiChu = r["GhiChu"] == DBNull.Value ? null : Convert.ToString(r["GhiChu"]);
            string slipStatus = Convert.ToString(r["TrangThaiPhieu"]);
            canEditSelected = r["CoTheSua"] != DBNull.Value && Convert.ToBoolean(r["CoTheSua"]);

            txtCode.Text = maKQ;
            txtSlipStatus.Text = slipStatus;
            txtResult.Text = ketQua;
            txtUnit.Text = donVi ?? string.Empty;
            txtRef.Text = thamChieu ?? string.Empty;
            txtNote.Text = ghiChu ?? string.Empty;
            dtpDate.Value = ngay;

            loading = true;
            try
            {
                var sampleTable = new DataTable();
                sampleTable.Columns.Add("MaMau", typeof(string));
                sampleTable.Columns.Add("HienThi", typeof(string));
                sampleTable.Rows.Add(maMau, maMau + " - " + maPhieu + " - " + tenBN + " (" + loaiMau + ")");
                cboSample.DisplayMember = "HienThi";
                cboSample.ValueMember = "MaMau";
                cboSample.DataSource = sampleTable;
                cboSample.SelectedIndex = 0;

                var testTable = new DataTable();
                testTable.Columns.Add("MaXN", typeof(string));
                testTable.Columns.Add("HienThi", typeof(string));
                testTable.Rows.Add(maXN, maXN + " - " + tenXN);
                cboTest.DisplayMember = "HienThi";
                cboTest.ValueMember = "MaXN";
                cboTest.DataSource = testTable;
                cboTest.SelectedIndex = 0;

                cboEmployee.SelectedValue = maNV;
            }
            finally
            {
                loading = false;
            }

            lblInfo.Text = string.Format("Bệnh nhân: {0}  •  Phiếu: {1}  •  Mẫu: {2} ({3}){4}",
                tenBN, maPhieu, maMau, loaiMau,
                canEditSelected ? string.Empty : Environment.NewLine + "Phiếu đã trả kết quả: không thể chỉnh sửa hoặc xóa kết quả này.");

            before = new KetQuaXetNghiem
            {
                MaKQ = maKQ,
                MaPhieu = maPhieu,
                MaXN = maXN,
                MaMau = maMau,
                KetQua = ketQua,
                DonVi = donVi,
                GiaTriThamChieu = thamChieu,
                MaNVThucHien = maNV,
                NgayThucHien = ngay,
                GhiChu = ghiChu
            };
            UpdateActionButtons();
        }

        private void LoadPendingTests()
        {
            var sampleRow = cboSample.SelectedItem as DataRowView;
            if (sampleRow == null)
            {
                cboTest.DataSource = null;
                txtUnit.Clear();
                txtRef.Clear();
                lblInfo.Text = string.Empty;
                return;
            }
            string maPhieu = Convert.ToString(sampleRow["MaPhieu"]);
            string loaiMau = Convert.ToString(sampleRow["LoaiMau"]);
            string tenBN = Convert.ToString(sampleRow["TenBenhNhan"]);
            string maMau = Convert.ToString(sampleRow["MaMau"]);
            DateTime sampleTime = (DateTime)sampleRow["ThoiGianLayMau"];

            txtSlipStatus.Text = Convert.ToString(sampleRow["TrangThaiPhieu"]);
            lblInfo.Text = string.Format("Bệnh nhân: {0}  •  Phiếu: {1}  •  Mẫu: {2} ({3})  •  Lấy lúc: {4:dd/MM/yyyy HH:mm}",
                tenBN, maPhieu, maMau, loaiMau, sampleTime);

            var tests = KetQuaXetNghiemDAL.PendingTestsForSample(maPhieu, loaiMau);
            cboTest.DisplayMember = "HienThi";
            cboTest.ValueMember = "MaXN";
            cboTest.DataSource = tests;
            ApplyTestSnapshot();
        }

        private void ApplyTestSnapshot()
        {
            var testRow = cboTest.SelectedItem as DataRowView;
            if (testRow == null)
            {
                txtUnit.Clear();
                txtRef.Clear();
                return;
            }
            txtUnit.Text = testRow["DonViTinh"] == DBNull.Value ? string.Empty : Convert.ToString(testRow["DonViTinh"]);
            txtRef.Text = testRow["GiaTriThamChieu"] == DBNull.Value ? string.Empty : Convert.ToString(testRow["GiaTriThamChieu"]);
        }

        private void BeginAdd()
        {
            var samples = KetQuaXetNghiemDAL.EligibleSamples();
            if (samples.Rows.Count == 0)
                throw new InvalidOperationException("Hiện không có mẫu xét nghiệm nào đủ điều kiện nhập kết quả.");

            loading = true;
            try
            {
                before = null;
                canEditSelected = false;
                txtCode.Clear();
                txtResult.Clear();
                txtUnit.Clear();
                txtRef.Clear();
                txtNote.Clear();
                dtpDate.Value = DateTime.Now;

                cboEmployee.DisplayMember = "HienThi";
                cboEmployee.ValueMember = "MaNV";
                cboEmployee.DataSource = KetQuaXetNghiemDAL.ActiveEmployees();
                if (UserSession.Current != null)
                    cboEmployee.SelectedValue = UserSession.Current.MaNV;

                cboSample.DisplayMember = "HienThi";
                cboSample.ValueMember = "MaMau";
                cboSample.DataSource = samples;
                cboSample.SelectedIndex = 0;
            }
            finally
            {
                loading = false;
            }

            LoadPendingTests();
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Add);
            txtResult.Focus();
        }

        private void BeginEdit()
        {
            if (before == null || !canEditSelected)
                throw new InvalidOperationException("Không thể sửa kết quả xét nghiệm này.");
            tabs.SelectedTab = tabDetail;
            SetMode(Mode.Edit);
            txtResult.Focus();
        }

        private void Save()
        {
            string maNV = cboEmployee.SelectedValue as string;
            string donVi = string.IsNullOrWhiteSpace(txtUnit.Text) ? null : txtUnit.Text.Trim();
            string thamChieu = string.IsNullOrWhiteSpace(txtRef.Text) ? null : txtRef.Text.Trim();
            string ghiChu = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            if (mode == Mode.Add)
            {
                var sampleRow = cboSample.SelectedItem as DataRowView;
                if (sampleRow == null)
                    throw new InvalidOperationException("Vui lòng chọn mẫu xét nghiệm.");
                var result = new KetQuaXetNghiem
                {
                    MaPhieu = Convert.ToString(sampleRow["MaPhieu"]),
                    MaMau = Convert.ToString(sampleRow["MaMau"]),
                    MaXN = cboTest.SelectedValue as string,
                    KetQua = txtResult.Text,
                    DonVi = donVi ?? string.Empty,
                    GiaTriThamChieu = thamChieu ?? string.Empty,
                    MaNVThucHien = maNV,
                    NgayThucHien = dtpDate.Value,
                    GhiChu = ghiChu
                };
                string ma = KetQuaXetNghiemDAL.Create(result);
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(ma);
                MessageBox.Show(this, "Đã lưu kết quả xét nghiệm " + ma + ".", "Kết quả xét nghiệm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (mode == Mode.Edit)
            {
                var result = new KetQuaXetNghiem
                {
                    MaKQ = before.MaKQ,
                    MaPhieu = before.MaPhieu,
                    MaMau = before.MaMau,
                    MaXN = before.MaXN,
                    KetQua = txtResult.Text,
                    DonVi = donVi,
                    GiaTriThamChieu = thamChieu,
                    MaNVThucHien = maNV,
                    NgayThucHien = dtpDate.Value,
                    GhiChu = ghiChu
                };
                KetQuaXetNghiemDAL.Update(result, before);
                string ma = before.MaKQ;
                SetMode(Mode.Browse);
                txtKeyword.Clear();
                Reload(ma);
                MessageBox.Show(this, "Đã cập nhật kết quả xét nghiệm " + ma + ".", "Kết quả xét nghiệm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Delete()
        {
            if (before == null || !canEditSelected)
                throw new InvalidOperationException("Không thể xóa kết quả xét nghiệm này.");
            string ma = before.MaKQ;
            if (MessageBox.Show(this, "Bạn có chắc muốn xóa kết quả " + ma + " không?", "Xóa kết quả xét nghiệm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            KetQuaXetNghiemDAL.Delete(ma);
            Reload();
            MessageBox.Show(this, "Đã xóa kết quả xét nghiệm " + ma + ".", "Kết quả xét nghiệm",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Run(Action work)
        {
            try { work(); }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Kết quả xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                string message;
                switch (ex.Number)
                {
                    case 2627: message = "Kết quả cho xét nghiệm này đã tồn tại trong phiếu."; break;
                    case 547: message = "Không thể lưu hoặc xóa kết quả do ràng buộc dữ liệu liên quan."; break;
                    default: message = "Không thể hoàn tất thao tác. Vui lòng kiểm tra kết nối SQL Server và tải lại danh sách."; break;
                }
                MessageBox.Show(this, message, "Kết quả xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show(this, "Không thể hoàn tất thao tác. Vui lòng kiểm tra cấu hình và dữ liệu.",
                    "Kết quả xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
