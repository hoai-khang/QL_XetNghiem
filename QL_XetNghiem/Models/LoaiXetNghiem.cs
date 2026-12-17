namespace QL_XetNghiem.Models
{
    internal sealed class LoaiXetNghiem
    {
        public string MaXN { get; set; }
        public string TenXN { get; set; }
        public string NhomXN { get; set; }
        public string LoaiMau { get; set; }
        public string DonViTinh { get; set; }
        public string GiaTriThamChieu { get; set; }
        public decimal DonGia { get; set; }
        public int? ThoiGianDuKien { get; set; }
        public bool TrangThai { get; set; }
    }
}
