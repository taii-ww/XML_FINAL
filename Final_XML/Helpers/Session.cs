using Final_XML.Models;

namespace Final_XML.Helpers
{
    public static class Session
    {
        // Lưu thông tin người dùng đang đăng nhập
        public static NguoiDung CurrentUser { get; set; }
    }
}