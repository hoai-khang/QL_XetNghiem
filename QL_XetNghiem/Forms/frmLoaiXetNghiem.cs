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
    public partial class frmLoaiXetNghiem : Form
    {
        private enum Mode { Browse, Add, Edit }
        private Mode mode;
        private const string ReferencedMessage = "Không thể xóa loại xét nghiệm vì đã phát sinh dữ liệu. Hãy chuyển sang Ngừng hoạt động nếu không còn sử dụng.";

        public frmLoaiXetNghiem()
        {
            InitializeComponent();
            btnThem.Click += Them_Click;
            btnSua.Click += Sua_Click;
            btnXoa.Click += Xoa_Click;
            btnLuu.Click += Luu_Click;
            btnHuy.Click += Huy_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnTimKiem.Click += TimKiem_Click;
            dgvLoaiXetNghiem.SelectionChanged += SelectionChanged;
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
            txtTenXN.ReadOnly = txtDonViTinh.ReadOnly = txtGiaTriThamChieu.ReadOnly = !editing;
            txtDonGia.ReadOnly = txtThoiGianDuKien.ReadOnly = !editing;
            cboNhomXN.Enabled = cboLoaiMau.Enabled = cboTrangThai.Enabled = editing;
            btnLuu.Enabled = btnHuy.Enabled = editing;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnLamMoi.Enabled = !editing;
            dgvLoaiXetNghiem.Enabled = search.Enabled = !editing;
        }

        private void Reload(string selectCode = null)
        {
            var table = LoaiXetNghiemDAL.TimKiem(txtTimKiem.Text);
            dgvLoaiXetNghiem.DataSource = table;
            string[] titles = { "Mã XN", "Tên xét nghiệm", "Nhóm xét nghiệm", "Loại mẫu", "Đơn vị tính", "Giá trị tham chiếu", "Đơn giá", "Thời gian (phút)", "Trạng thái" };
            foreach (DataColumn col in table.Columns)
                dgvLoaiXetNghiem.Columns[col.ColumnName].HeaderText = titles[col.Ordinal];
            dgvLoaiXetNghiem.Columns["DonGia"].DefaultCellStyle.Format = "N2";
            if (txtTimKiem.Text.Trim().Length == 0)
            {
                cboNhomXN.Items.Clear();
                cboLoaiMau.Items.Clear();
                foreach (DataRow row in table.Rows)
                {
                    if (!cboNhomXN.Items.Contains(row["NhomXN"])) cboNhomXN.Items.Add(row["NhomXN"]);
                    if (!cboLoaiMau.Items.Contains(row["LoaiMau"])) cboLoaiMau.Items.Add(row["LoaiMau"]);
                }
            }
            dgvLoaiXetNghiem.ClearSelection();
            if (selectCode != null)
                foreach (DataGridViewRow row in dgvLoaiXetNghiem.Rows)
                    if (Equals(row.Cells["MaXN"].Value, selectCode))
                    {
                        dgvLoaiXetNghiem.CurrentCell = row.Cells["MaXN"];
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
            var row = dgvLoaiXetNghiem.SelectedRows.Count == 0 ? null :
                dgvLoaiXetNghiem.SelectedRows[0].DataBoundItem as DataRowView;
            FillFields(row);
        }

        private void FillFields(DataRowView row)
        {
            txtMaXN.Text = Convert.ToString(row?["MaXN"]);
            txtTenXN.Text = Convert.ToString(row?["TenXN"]);
            cboNhomXN.Text = Convert.ToString(row?["NhomXN"]);
            cboLoaiMau.Text = Convert.ToString(row?["LoaiMau"]);
            txtDonViTinh.Text = Convert.ToString(row?["DonViTinh"]);
            txtGiaTriThamChieu.Text = Convert.ToString(row?["GiaTriThamChieu"]);
            txtDonGia.Text = Convert.ToString(row?["DonGia"]);
            txtThoiGianDuKien.Text = Convert.ToString(row?["ThoiGianDuKien"]);
            cboTrangThai.SelectedIndex = row == null ? (mode == Mode.Add ? 0 : -1) : cboTrangThai.Items.IndexOf(row["TrangThai"]);
        }

        private static string Optional(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private void Notify(string text)
        {
            MessageBox.Show(this, text, "Loại xét nghiệm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Invalid(Control field, string text)
        {
            Notify(text);
            field.Focus();
            return false;
        }

        private bool ValidateItem(LoaiXetNghiem xn)
        {
            if (xn.TenXN.Length == 0) return Invalid(txtTenXN, "Vui lòng nhập tên xét nghiệm.");
            if (xn.NhomXN.Length == 0) return Invalid(cboNhomXN, "Vui lòng nhập nhóm xét nghiệm.");
            if (xn.LoaiMau.Length == 0) return Invalid(cboLoaiMau, "Vui lòng nhập loại mẫu.");
            decimal price;
            if (!decimal.TryParse(txtDonGia.Text.Trim(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.CurrentCulture, out price) || price < 0 || price > 9999999999999999.99m || decimal.Round(price, 2) != price)
                return Invalid(txtDonGia, "Đơn giá phải là số hợp lệ và không được âm.");
            xn.DonGia = price;
            if (!string.IsNullOrWhiteSpace(txtThoiGianDuKien.Text))
            {
                int minutes;
                if (!int.TryParse(txtThoiGianDuKien.Text, out minutes) || minutes <= 0)
                    return Invalid(txtThoiGianDuKien, "Thời gian dự kiến phải là số nguyên dương (phút).");
                xn.ThoiGianDuKien = minutes;
            }
            return true;
        }

        private void Them_Click(object sender, EventArgs e)
        {
            SetMode(Mode.Add);
            FillFields(null);
            txtTenXN.Focus();
        }

        private void Sua_Click(object sender, EventArgs e)
        {
            if (txtMaXN.Text.Length == 0) { Notify("Vui lòng chọn loại xét nghiệm cần sửa."); return; }
            SetMode(Mode.Edit);
            txtTenXN.Focus();
        }

        private void Luu_Click(object sender, EventArgs e)
        {
            var xn = new LoaiXetNghiem
            {
                MaXN = Optional(txtMaXN.Text), TenXN = txtTenXN.Text.Trim(),
                NhomXN = cboNhomXN.Text.Trim(), LoaiMau = cboLoaiMau.Text.Trim(),
                DonViTinh = Optional(txtDonViTinh.Text), GiaTriThamChieu = Optional(txtGiaTriThamChieu.Text),
                TrangThai = cboTrangThai.SelectedIndex == 0
            };
            if (!ValidateItem(xn)) return;
            RunDatabase(() =>
            {
                if (mode == Mode.Add)
                    xn.MaXN = LoaiXetNghiemDAL.Them(xn);
                else if (!LoaiXetNghiemDAL.Sua(xn))
                {
                    Notify("Hồ sơ đã bị xóa. Vui lòng tải lại danh sách.");
                    SetMode(Mode.Browse);
                    Reload();
                    return;
                }
                SetMode(Mode.Browse);
                txtTimKiem.Clear();
                Notify("Đã lưu loại xét nghiệm.");
                Reload(xn.MaXN);
            });
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaXN.Text;
            if (ma.Length == 0) { Notify("Vui lòng chọn loại xét nghiệm cần xóa."); return; }
            if (MessageBox.Show(this, "Bạn có chắc muốn xóa loại xét nghiệm này không?", "Xóa loại xét nghiệm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            RunDatabase(() =>
            {
                if (LoaiXetNghiemDAL.CoThamChieu(ma))
                {
                    Notify(ReferencedMessage);
                    return;
                }
                Notify(LoaiXetNghiemDAL.Xoa(ma) ? "Đã xóa loại xét nghiệm." : "Hồ sơ đã bị xóa.");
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
                    case 2627: message = "Mã hoặc tên xét nghiệm đã tồn tại."; break;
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
