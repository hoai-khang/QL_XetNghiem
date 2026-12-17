namespace QL_XetNghiem.Models
{
    internal sealed class ChiTietPhieuXetNghiem
    {
        public string MaPhieu { get; set; }
        public string MaXN { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGia; } }

        // Thông tin hiển thị từ danh mục.
        public string TenXN { get; set; }
        public string NhomXN { get; set; }
        public string LoaiMau { get; set; }
    }
}
