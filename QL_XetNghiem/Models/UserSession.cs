namespace QL_XetNghiem.Models
{
    public sealed class UserSession
    {
        public static UserSession Current { get; internal set; }
        public string MaTK { get; }
        public string TenDangNhap { get; }
        public string MaNV { get; }
        public string HoTen { get; }
        public string VaiTro { get; }

        internal UserSession(string maTK, string tenDangNhap, string maNV, string hoTen, string vaiTro)
        {
            MaTK = maTK;
            TenDangNhap = tenDangNhap;
            MaNV = maNV;
            HoTen = hoTen;
            VaiTro = vaiTro;
        }
    }
}
