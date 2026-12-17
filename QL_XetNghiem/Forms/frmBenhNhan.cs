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
    public partial class frmBenhNhan : Form
    {
        private enum Mode { Browse, Add, Edit }
        private Mode mode;

        public frmBenhNhan()
        {
            InitializeComponent();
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
            SetMode(Mode.Browse);
            RunDatabase(() => Reload());
        }

        private void SetMode(Mode next)
        {
            mode = next;
            bool editing = next != Mode.Browse;
            txtHoTen.ReadOnly = txtSDT.ReadOnly = txtCCCD.ReadOnly = !editing;
            txtDiaChi.ReadOnly = txtGhiChu.ReadOnly = !editing;
            dtpNgaySinh.Enabled = cboGioiTinh.Enabled = btnLuu.Enabled = btnHuy.Enabled = editing;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnLamMoi.Enabled = !editing;
            dgvBenhNhan.Enabled = search.Enabled = !editing;
        }

        private void Reload(string selectCode = null) 
        {
            var table = BenhNhanDAL.TimKiem(txtTimKiem.Text);
            dgvBenhNhan.DataSource = table;
            string[] titles = { "Mã BN", "Họ tên", "Ngày sinh", "Giới tính", "Số điện thoại", "Địa chỉ", "CCCD", "Ghi chú" };
            foreach (DataColumn col in table.Columns)
                dgvBenhNhan.Columns[col.ColumnName].HeaderText = titles[col.Ordinal];
            dgvBenhNhan.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvBenhNhan.ClearSelection();
            if (selectCode != null)
                foreach (DataGridViewRow row in dgvBenhNhan.Rows)
                    if (Equals(row.Cells["MaBN"].Value, selectCode))
                    {
                        dgvBenhNhan.CurrentCell = row.Cells["MaBN"];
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
            var row = dgvBenhNhan.SelectedRows.Count == 0 ? null :
                dgvBenhNhan.SelectedRows[0].DataBoundItem as DataRowView;
            FillFields(row);
        }

        private void FillFields(DataRowView row)
        {
            txtMaBN.Text = Convert.ToString(row?["MaBN"]);
            txtHoTen.Text = Convert.ToString(row?["HoTen"]);
            txtSDT.Text = Convert.ToString(row?["SDT"]);
            txtDiaChi.Text = Convert.ToString(row?["DiaChi"]);
            txtCCCD.Text = Convert.ToString(row?["CCCD"]);
            txtGhiChu.Text = Convert.ToString(row?["GhiChu"]);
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
            MessageBox.Show(this, text, "Bệnh nhân", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Invalid(Control field, string text)
        {
            Notify(text);
            field.Focus();
            return false;
        }

        private bool ValidatePatient(BenhNhan bn)
        {
            if (bn.HoTen.Length == 0)
                return Invalid(txtHoTen, "Vui lòng nhập họ tên bệnh nhân.");
            if (bn.NgaySinh > DateTime.Today)
                return Invalid(dtpNgaySinh, "Ngày sinh không được lớn hơn ngày hiện tại.");
            if (bn.SDT != null && !Regex.IsMatch(bn.SDT, @"\A[0-9]{9,11}\z"))
                return Invalid(txtSDT, "Số điện thoại phải gồm 9 đến 11 chữ số.");
            if (bn.CCCD != null && !Regex.IsMatch(bn.CCCD, @"\A[0-9]{12}\z"))
                return Invalid(txtCCCD, "CCCD phải gồm 12 chữ số.");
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
            if (txtMaBN.Text.Length == 0) { Notify("Vui lòng chọn bệnh nhân cần sửa."); return; }
            SetMode(Mode.Edit);
            txtHoTen.Focus();
        }

        private void Luu_Click(object sender, EventArgs e)
        {
            var bn = new BenhNhan
            {
                MaBN = Optional(txtMaBN.Text), HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : (DateTime?)null,
                GioiTinh = Optional(cboGioiTinh.Text), SDT = Optional(txtSDT.Text),
                DiaChi = Optional(txtDiaChi.Text), CCCD = Optional(txtCCCD.Text),
                GhiChu = Optional(txtGhiChu.Text)
            };
            if (!ValidatePatient(bn)) return;
            RunDatabase(() =>
            {
                if (BenhNhanDAL.TrungCCCD(bn.CCCD, bn.MaBN))
                {
                    Invalid(txtCCCD, "CCCD đã tồn tại trong hệ thống.");
                    return;
                }
                if (mode == Mode.Add)
                    bn.MaBN = BenhNhanDAL.Them(bn);
                else if (!BenhNhanDAL.Sua(bn))
                {
                    Notify("Hồ sơ đã bị xóa. Vui lòng tải lại danh sách.");
                    SetMode(Mode.Browse);
                    Reload();
                    return;
                }
                SetMode(Mode.Browse);
                txtTimKiem.Clear();
                Notify("Đã lưu hồ sơ bệnh nhân.");
                Reload(bn.MaBN);
            });
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaBN.Text;
            if (ma.Length == 0) { Notify("Vui lòng chọn bệnh nhân cần xóa."); return; }
            if (MessageBox.Show(this, "Bạn có chắc muốn xóa bệnh nhân này không?", "Xóa bệnh nhân",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            RunDatabase(() =>
            {
                Notify(BenhNhanDAL.Xoa(ma) ? "Đã xóa bệnh nhân." : "Hồ sơ đã bị xóa.");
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
                    case 2601: message = "CCCD đã tồn tại trong hệ thống."; break;
                    case 2627: message = "Mã bệnh nhân đã tồn tại."; break;
                    case 547: message = "Không thể xóa bệnh nhân vì đã phát sinh phiếu xét nghiệm."; break;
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
