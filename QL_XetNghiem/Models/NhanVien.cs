using System;

namespace QL_XetNghiem.Models
{
    internal sealed class NhanVien
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SDT { get; set; }
        public string ChucVu { get; set; }
        public bool TrangThai { get; set; }
    }
}
