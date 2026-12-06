using System;
using System.Collections.Generic;

namespace Final_XML.Models
{
    public class DeThi
    {
        public string MaDeThi { get; set; }
        public string TenDeThi { get; set; }
        public string MaMonHoc { get; set; }
        public string NguoiTao { get; set; }
        public int ThoiGianLamBai { get; set; }
        public string NgayTao { get; set; }

        // Danh sách mã câu hỏi (thứ tự trong List chính là ThuTu)
        public List<string> CacCauHoi { get; set; }

        public DeThi()
        {
            CacCauHoi = new List<string>();
        }
    }
}