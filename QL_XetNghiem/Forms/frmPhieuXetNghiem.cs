using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using QL_XetNghiem.DAL;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.Forms
{
    public partial class frmPhieuXetNghiem : Form
    {
        private readonly BindingList<ChiTietPhieuXetNghiem> lines = new BindingList<ChiTietPhieuXetNghiem>();
        private PhieuXetNghiem before;
        private DataTable original;
        private bool editing, loading, canEditSelected;

        public frmPhieuXetNghiem()
        {
            InitializeComponent();
            tabs.Selecting += (s,e) => { if (editing && e.TabPage==list) e.Cancel=true; };
            create.Click += (s,e) => Run(() => BeginEdit(true));
            edit.Click += (s,e) => Run(() => BeginEdit(false));
            save.Click += (s,e) => Run(Save);
            cancel.Click += (s,e) => Run(() => { SetEditing(false); SelectSlip(); });
            refresh.Click += (s,e) => Run(() => { keyword.Clear(); Reload(); });
            find.Click += (s,e) => Run(() => Reload());
            slips.CurrentCellChanged += (s,e) => { if (!loading && !editing) Run(SelectSlip); };
            slips.CellDoubleClick += (s,e) => { if (e.RowIndex>=0) tabs.SelectedTab=detail; };
            delete.Click += (s,e) => Run(Delete);
            add.Click += (s,e) => Run(AddLine);
            remove.Click += (s,e) => { if (SelectedLine!=null) lines.Remove(SelectedLine); };
            grid.CurrentCellChanged += (s,e) => SyncQuantityFromSelection();
            change.Click += (s,e) => Run(() => {
                if (SelectedLine==null) return;
                int quantity = (int)qty.Value;
                CheckLineAmount(SelectedLine.DonGia, quantity, SelectedLine);
                SelectedLine.SoLuong = quantity;
                lines.ResetBindings();
            });
            lines.ListChanged += (s,e) => Run(UpdateTotal);
            test.SelectedIndexChanged += (s,e) => {
                var r=test.SelectedItem as DataRowView;
                testInfo.Text=r==null ? "" : string.Format("{0}  •  {1}  •  Đơn giá: {2:N2}",r["NhomXN"],r["LoaiMau"],r["DonGia"]);
            };
        }

        private ChiTietPhieuXetNghiem SelectedLine { get { return grid.CurrentRow?.DataBoundItem as ChiTietPhieuXetNghiem; } }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            var user=UserSession.Current;
            if (user==null || (user.VaiTro!="Admin" && user.VaiTro!="TiepNhan")) { Close(); return; }
            grid.DataSource=lines;
            grid.Columns["MaPhieu"].Visible=false;
            Headers(grid, new[]{"MaXN","TenXN","NhomXN","LoaiMau","SoLuong","DonGia","ThanhTien"},
                new[]{"Mã XN","Tên xét nghiệm","Nhóm","Loại mẫu","Số lượng","Đơn giá","Thành tiền"});
            grid.Columns["DonGia"].DefaultCellStyle.Format=grid.Columns["ThanhTien"].DefaultCellStyle.Format="N2";
            UpdateTotal();
            SetEditing(false);
            Run(() => Reload());
        }

        private static void Headers(DataGridView view,string[] fields,string[] titles)
        {
            for(int i=0;i<fields.Length;i++)
            {
                view.Columns[fields[i]].HeaderText=titles[i];
                view.Columns[fields[i]].DisplayIndex=i;
            }
        }

        private void Reload(string selected=null)
        {
            loading=true;
            try
            {
                patient.DisplayMember="HienThi"; patient.ValueMember="MaBN";
                patient.DataSource=PhieuXetNghiemDAL.Patients();
                slips.DataSource=PhieuXetNghiemDAL.Search(keyword.Text);
                slips.Columns["MaNVLap"].Visible=false;
                if (slips.Columns.Contains("CoTheSua")) slips.Columns["CoTheSua"].Visible=false;
                Headers(slips,new[]{"MaPhieu","NgayLap","MaBN","HoTen","NguoiLap","TrangThai","GhiChu"},
                    new[]{"Mã phiếu","Ngày lập","Mã BN","Tên bệnh nhân","Người lập","Trạng thái","Ghi chú"});
                foreach(DataGridViewRow row in slips.Rows)
                    if (Equals(row.Cells["MaPhieu"].Value,selected)) slips.CurrentCell=row.Cells["MaPhieu"];
            }
            finally { loading=false; }
            SelectSlip();
        }

        private void SelectSlip()
        {
            var r=slips.CurrentRow?.DataBoundItem as DataRowView;
            before=null;
            original=null;
            canEditSelected=false;
            lines.Clear();
            code.Text=Convert.ToString(r?["MaPhieu"]);
            date.Text=Convert.ToString(r?["NgayLap"]);
            employee.Text=Convert.ToString(r?["NguoiLap"]);
            status.Text=Convert.ToString(r?["TrangThai"]);
            note.Text=Convert.ToString(r?["GhiChu"]);
            patient.SelectedIndex=-1;
            if(r==null) { UpdateActionButtons(); return; }
            patient.SelectedValue=r["MaBN"];
            canEditSelected=r.Row.Table.Columns.Contains("CoTheSua") && r["CoTheSua"]!=DBNull.Value && Convert.ToBoolean(r["CoTheSua"]);
            original=PhieuXetNghiemDAL.Details(code.Text);
            foreach(DataRow d in original.Rows)
            {
                var line=Line(d, (int)d["SoLuong"]);
                line.MaPhieu=code.Text;
                lines.Add(line);
            }
            before=new PhieuXetNghiem {MaPhieu=code.Text, MaBN=(string)r["MaBN"],NgayLap=(DateTime)r["NgayLap"],
                MaNVLap=(string)r["MaNVLap"],TrangThai=status.Text,
                GhiChu=string.IsNullOrWhiteSpace(note.Text) ? null : note.Text.Trim()};
            UpdateActionButtons();
        }

        private static ChiTietPhieuXetNghiem Line(DataRow r,int quantity)
        {
            return new ChiTietPhieuXetNghiem {MaXN=(string)r["MaXN"],TenXN=(string)r["TenXN"],
                NhomXN=(string)r["NhomXN"],LoaiMau=(string)r["LoaiMau"],DonGia=(decimal)r["DonGia"],SoLuong=quantity};
        }

        private void SetEditing(bool value)
        {
            editing=value;
            list.Enabled=create.Enabled=refresh.Enabled=!value;
            patient.Enabled=picker.Enabled=save.Enabled=cancel.Enabled=value;
            note.ReadOnly=!value;
            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            bool allow = !editing && before != null && canEditSelected;
            edit.Enabled = allow;
            delete.Enabled = allow;
        }

        private void SyncQuantityFromSelection()
        {
            var line = SelectedLine;
            if (line == null) return;
            int value = line.SoLuong;
            if (value < qty.Minimum) value = (int)qty.Minimum;
            if (value > qty.Maximum) value = (int)qty.Maximum;
            qty.Value = value;
        }

        private void UpdateTotal()
        {
            decimal sum = 0m;
            foreach (var line in lines)
            {
                decimal lineTotal = checked(line.SoLuong * line.DonGia);
                if (lineTotal > PhieuXetNghiemDAL.MaxAmount)
                    throw new OverflowException("Thành tiền vượt quá giới hạn cho phép.");
                sum = checked(sum + lineTotal);
                if (sum > PhieuXetNghiemDAL.MaxAmount)
                    throw new OverflowException("Tổng tiền vượt quá giới hạn cho phép.");
            }
            total.Text = "Tổng tiền dự kiến: " + sum.ToString("N2");
        }

        private void CheckLineAmount(decimal price, int quantity, ChiTietPhieuXetNghiem replacing)
        {
            decimal lineTotal = checked(price * quantity);
            if (lineTotal > PhieuXetNghiemDAL.MaxAmount)
                throw new OverflowException("Thành tiền vượt quá giới hạn cho phép.");
            decimal sum = lineTotal;
            foreach (var line in lines)
            {
                if (ReferenceEquals(line, replacing)) continue;
                sum = checked(sum + checked(line.SoLuong * line.DonGia));
                if (sum > PhieuXetNghiemDAL.MaxAmount)
                    throw new OverflowException("Tổng tiền vượt quá giới hạn cho phép.");
            }
        }

        private void BeginEdit(bool fresh)
        {
            if(!fresh && before==null) throw new InvalidOperationException("Vui lòng chọn phiếu.");
            if(!fresh && before.TrangThai!=PhieuXetNghiemDAL.ChoLayMau)
                throw new InvalidOperationException("Không thể sửa phiếu vì quy trình xét nghiệm đã bắt đầu.");
            test.DisplayMember="TenXN"; test.ValueMember="MaXN";
            var activeTests = PhieuXetNghiemDAL.ActiveTests();
            test.DataSource=activeTests;
            if (activeTests.Rows.Count == 0) testInfo.Text = "";
            qty.Value=1;
            if(fresh)
            {
                original=null; before=null; lines.Clear(); code.Clear(); note.Clear();
                patient.SelectedIndex=-1; date.Text=DateTime.Now.ToString();
                employee.Text=UserSession.Current.HoTen; status.Text=PhieuXetNghiemDAL.ChoLayMau;
            }
            tabs.SelectedTab=detail;
            SetEditing(true);
        }

        private void AddLine()
        {
            var r=test.SelectedItem as DataRowView;
            if(r==null) throw new InvalidOperationException("Vui lòng chọn xét nghiệm đang hoạt động.");
            if(lines.Any(x=>x.MaXN==(string)r["MaXN"])) throw new InvalidOperationException("Xét nghiệm này đã có trong phiếu.");
            int quantity = (int)qty.Value;
            CheckLineAmount((decimal)r["DonGia"], quantity, null);
            lines.Add(Line(r.Row, quantity));
        }

        private void Save()
        {
            string normalizedNote = string.IsNullOrWhiteSpace(note.Text) ? null : note.Text.Trim();
            var slip=new PhieuXetNghiem {MaPhieu=before?.MaPhieu,MaBN=patient.SelectedValue as string,GhiChu=normalizedNote};
            string ma=PhieuXetNghiemDAL.Save(slip,lines,original,before);
            SetEditing(false); keyword.Clear(); Reload(ma);
            MessageBox.Show(this,"Đã lưu phiếu xét nghiệm "+ma+".","Phiếu xét nghiệm",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void Delete()
        {
            if(before==null) throw new InvalidOperationException("Vui lòng chọn phiếu.");
            string ma = before.MaPhieu;
            if(MessageBox.Show(this,"Xóa phiếu "+ma+" và toàn bộ chi tiết?","Xóa phiếu",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            PhieuXetNghiemDAL.Delete(ma);
            Reload();
            MessageBox.Show(this,"Đã xóa phiếu xét nghiệm "+ma+".","Phiếu xét nghiệm",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void Run(Action work)
        {
            try { work(); }
            catch(InvalidOperationException ex) { MessageBox.Show(this,ex.Message,"Phiếu xét nghiệm",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            catch(OverflowException) { MessageBox.Show(this,"Số lượng hoặc giá trị tiền vượt quá giới hạn cho phép.","Phiếu xét nghiệm",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            catch(SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                string message = ex.Number == 8115
                    ? "Giá trị số vượt quá giới hạn cho phép."
                    : "Không thể hoàn tất thao tác. Hãy kiểm tra dữ liệu và tải lại danh sách.";
                MessageBox.Show(this,message,"Phiếu xét nghiệm",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            catch(Exception ex) when (ex is ConfigurationErrorsException || ex is ArgumentException)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MessageBox.Show(this,"Không thể hoàn tất thao tác. Vui lòng kiểm tra cấu hình và dữ liệu.","Phiếu xét nghiệm",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}
