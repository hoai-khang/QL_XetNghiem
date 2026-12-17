using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmNhanVien : Form
    {
        private enum Mode { Browse, Add, Edit }
        private Mode mode;
        private const string ReferencedMessage = "Không thể xóa nhân viên vì đã phát sinh dữ liệu liên quan. Hãy chuyển trạng thái sang Ngừng hoạt động nếu nhân viên không còn làm việc.";

        public frmNhanVien()
        {
            InitializeComponent();
            btnThem.Click += Them_Click;
            btnSua.Click += Sua_Click;
            btnXoa.Click += Xoa_Click;
            btnLuu.Click += Luu_Click;
            btnHuy.Click += Huy_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnTimKiem.Click += TimKiem_Click;
            dgvNhanVien.SelectionChanged += SelectionChanged;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            var user = UserSession.Current;
            if (user == null || user.VaiTro != "Admin")
            {
                Close();
                return;
            }
            SetMode(Mode.Browse);
            RunDatabase(() => Reload());
        }

        private void SetMode(Mode next)
        {
            mode = next;
            bool editing = next != Mode.Browse;
            txtHoTen.ReadOnly = txtSDT.ReadOnly = !editing;
            cboChucVu.Enabled = cboTrangThai.Enabled = editing;
            dtpNgaySinh.Enabled = cboGioiTinh.Enabled = btnLuu.Enabled = btnHuy.Enabled = editing;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnLamMoi.Enabled = !editing;
            dgvNhanVien.Enabled = search.Enabled = !editing;
        }

        private void Reload(string selectCode = null)
        {
            var table = NhanVienDAL.TimKiem(txtTimKiem.Text);
            dgvNhanVien.DataSource = table;
            string[] titles = { "Mã NV", "Họ tên", "Ngày sinh", "Giới tính", "Số điện thoại", "Chức vụ", "Trạng thái" };
            foreach (DataColumn col in table.Columns)
                dgvNhanVien.Columns[col.ColumnName].HeaderText = titles[col.Ordinal];
            dgvNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvNhanVien.ClearSelection();
            if (selectCode != null)
                foreach (DataGridViewRow row in dgvNhanVien.Rows)
                    if (Equals(row.Cells["MaNV"].Value, selectCode))
                    {
                        dgvNhanVien.CurrentCell = row.Cells["MaNV"];
                        row.Selected = true;
                        break;
                    }
            DisplaySelection();
        }

        private void SelectionChanged(object sender, EventArgs e)
        {
            if (mode == Mode.Browse) DisplaySelection();
        }

        private void DisplaySelection()
        {
            var row = dgvNhanVien.SelectedRows.Count == 0 ? null :
                dgvNhanVien.SelectedRows[0].DataBoundItem as DataRowView;
            FillFields(row);
        }

        private void FillFields(DataRowView row)
        {
            txtMaNV.Text = Convert.ToString(row?["MaNV"]);
            txtHoTen.Text = Convert.ToString(row?["HoTen"]);
            txtSDT.Text = Convert.ToString(row?["SDT"]);
            string position = Convert.ToString(row?["ChucVu"]);
            if (position.Length > 0 && !cboChucVu.Items.Contains(position))
                cboChucVu.Items.Add(position);
            cboChucVu.SelectedIndex = cboChucVu.Items.IndexOf(position);
            cboTrangThai.SelectedIndex = row == null ? (mode == Mode.Add ? 0 : -1) : ((bool)row["TrangThai"] ? 0 : 1);
            cboGioiTinh.SelectedItem = Convert.ToString(row?["GioiTinh"]);
            var birth = row?["NgaySinh"] as DateTime?;
            dtpNgaySinh.Value = birth ?? DateTime.Today;
            dtpNgaySinh.Checked = birth.HasValue;
        }

        private static string Optional(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private void Notify(string text)
        {
            MessageBox.Show(this, text, "Nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Invalid(Control field, string text)
        {
            Notify(text);
            field.Focus();
            return false;
        }

        private bool ValidateEmployee(NhanVien nv)
        {
            if (nv.HoTen.Length == 0)
                return Invalid(txtHoTen, "Vui lòng nhập họ tên nhân viên.");
            if (nv.NgaySinh > DateTime.Today)
                return Invalid(dtpNgaySinh, "Ngày sinh không được lớn hơn ngày hiện tại.");
            if (nv.SDT != null && !Regex.IsMatch(nv.SDT, @"\A[0-9]{9,11}\z"))
                return Invalid(txtSDT, "Số điện thoại phải gồm 9 đến 11 chữ số.");
            if (string.IsNullOrWhiteSpace(nv.ChucVu))
                return Invalid(cboChucVu, "Vui lòng chọn chức vụ.");
            if (!nv.TrangThai && nv.MaNV == UserSession.Current.MaNV)
                return Invalid(cboTrangThai, "Không thể ngừng hoạt động nhân viên đang đăng nhập.");
            return true;
        }

        private void Them_Click(object sender, EventArgs e)
        {
            SetMode(Mode.Add);
            FillFields(null);
            txtHoTen.Focus();
        }

        private void Sua_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Length == 0) { Notify("Vui lòng chọn nhân viên cần sửa."); return; }
            SetMode(Mode.Edit);
            txtHoTen.Focus();
        }

        private void Luu_Click(object sender, EventArgs e)
        {
            var nv = new NhanVien
            {
                MaNV = Optional(txtMaNV.Text), HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : (DateTime?)null,
                GioiTinh = Optional(cboGioiTinh.Text), SDT = Optional(txtSDT.Text),
                ChucVu = cboChucVu.Text, TrangThai = cboTrangThai.SelectedIndex == 0
            };
            if (!ValidateEmployee(nv)) return;
            RunDatabase(() =>
            {
                if (mode == Mode.Add)
                    nv.MaNV = NhanVienDAL.Them(nv);
                else if (!NhanVienDAL.Sua(nv))
                {
                    Notify("Hồ sơ đã bị xóa. Vui lòng tải lại danh sách.");
                    SetMode(Mode.Browse);
                    Reload();
                    return;
                }
                SetMode(Mode.Browse);
                txtTimKiem.Clear();
                Notify(nv.TrangThai ? "Đã lưu hồ sơ nhân viên." : "Đã lưu trạng thái Ngừng hoạt động. Nếu có tài khoản liên quan, hãy kiểm tra tại Quản lý tài khoản.");
                Reload(nv.MaNV);
            });
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text;
            if (ma.Length == 0) { Notify("Vui lòng chọn nhân viên cần xóa."); return; }
            if (MessageBox.Show(this, "Bạn có chắc muốn xóa nhân viên này không?", "Xóa nhân viên",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            RunDatabase(() =>
            {
                if (NhanVienDAL.CoThamChieu(ma))
                {
                    Notify(ReferencedMessage);
                    return;
                }
                Notify(NhanVienDAL.Xoa(ma) ? "Đã xóa nhân viên." : "Hồ sơ đã bị xóa.");
                Reload();
            });
        }

        private void Huy_Click(object sender, EventArgs e)
        {
            SetMode(Mode.Browse);
            DisplaySelection();
        }

        private void LamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            RunDatabase(() => Reload());
        }

        private void TimKiem_Click(object sender, EventArgs e)
        {
            RunDatabase(() => Reload());
        }

        private void RunDatabase(Action action)
        {
            try { action(); }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                string message;
                switch (ex.Number)
                {
                    case 2627: message = "Mã nhân viên đã tồn tại."; break;
                    case 547: message = ReferencedMessage; break;
                    default: message = "Không thể hoàn tất thao tác. Vui lòng kiểm tra kết nối SQL Server và tải lại danh sách."; break;
                }
                Notify(message);
            }
            catch (Exception ex) when (ex is ConfigurationErrorsException || ex is InvalidOperationException || ex is ArgumentException)
            {
                Trace.TraceError(ex.ToString());
                Notify("Không thể hoàn tất thao tác. Vui lòng kiểm tra cấu hình và tải lại danh sách.");
            }
        }
    }
}
