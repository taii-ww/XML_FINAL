namespace Final_XML.Models
{
    public class NguoiDung
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string Quyen { get; set; }

        public NguoiDung() { }

        public NguoiDung(string tenDangNhap, string matKhau, string hoTen, string quyen)
        {
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            HoTen = hoTen;
            Quyen = quyen;
        }
    }
}