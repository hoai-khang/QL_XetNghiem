using System;

namespace QL_XetNghiem.Models
{
    internal sealed class HoaDon
    {
        public string MaHD { get; set; }
        public string MaPhieu { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhTien { get { return TongTien - GiamGia; } }
        public string PhuongThucThanhToan { get; set; }
        public string MaNVThu { get; set; }
        public string TrangThai { get; set; }
    }
}
