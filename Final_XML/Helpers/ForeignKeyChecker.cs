using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Final_XML.Helpers
{
    public static class ForeignKeyChecker
    {
        // Sửa: Cho phép truyền vào XDocument mới đang chuẩn bị lưu (nếu có)
        public static List<string> CheckAll(XDocument newMonHoc = null, XDocument newCauHoi = null, XDocument newDeThi = null, XDocument newNguoiDung = null)
        {
            List<string> errors = new List<string>();

            var docMonHoc = newMonHoc ?? XmlHelper.LoadXml("MonHoc.xml");
            var docCauHoi = newCauHoi ?? XmlHelper.LoadXml("CauHoi.xml");
            var docDeThi = newDeThi ?? XmlHelper.LoadXml("DeThi.xml");
            var docNguoiDung = newNguoiDung ?? XmlHelper.LoadXml("NguoiDung.xml");

            if (docMonHoc == null || docCauHoi == null || docDeThi == null || docNguoiDung == null)
            {
                errors.Add("Không thể đọc đủ 4 file XML để kiểm tra khóa ngoại.");
                return errors;
            }

            var dsMaMon = docMonHoc.Descendants("MonHoc").Select(x => x.Element("MaMonHoc")?.Value).ToList();
            var dsMaCauHoi = docCauHoi.Descendants("CauHoi").Select(x => x.Element("MaCauHoi")?.Value).ToList();
            var dsTenDangNhap = docNguoiDung.Descendants("NguoiDung").Select(x => x.Element("TenDangNhap")?.Value).ToList();

            var dictCauHoi_MonHoc = docCauHoi.Descendants("CauHoi")
                .GroupBy(x => x.Element("MaCauHoi")?.Value)
                .Where(g => g.Key != null)
                .ToDictionary(g => g.Key, g => g.First().Element("MaMonHoc")?.Value);

            foreach (var ch in docCauHoi.Descendants("CauHoi"))
            {
                string maCH = ch.Element("MaCauHoi")?.Value;
                string maMH = ch.Element("MaMonHoc")?.Value;
                if (!dsMaMon.Contains(maMH))
                    errors.Add($"Câu hỏi {maCH} tham chiếu môn {maMH} không tồn tại trong MonHoc.xml.");
            }

            foreach (var dt in docDeThi.Descendants("DeThi"))
            {
                string maDT = dt.Element("MaDeThi")?.Value;
                string maMH_De = dt.Element("MaMonHoc")?.Value;
                string nguoiTao = dt.Element("NguoiTao")?.Value;

                if (!dsMaMon.Contains(maMH_De))
                    errors.Add($"Đề thi {maDT} tham chiếu môn {maMH_De} không tồn tại trong MonHoc.xml.");

                if (!dsTenDangNhap.Contains(nguoiTao))
                    errors.Add($"Đề thi {maDT} có người tạo '{nguoiTao}' không tồn tại trong NguoiDung.xml.");

                var cacCauHoiTrongDe = dt.Element("CacCauHoi")?.Elements("MaCauHoi").Select(x => x.Value).ToList() ?? new List<string>();
                foreach (var maCH in cacCauHoiTrongDe)
                {
                    if (!dsMaCauHoi.Contains(maCH))
                    {
                        errors.Add($"Đề thi {maDT} chứa câu hỏi {maCH} không tồn tại trong CauHoi.xml.");
                        continue;
                    }

                    if (!dictCauHoi_MonHoc.TryGetValue(maCH, out string maMH_CauHoi))
                    {
                        errors.Add($"Đề thi {maDT} chứa câu hỏi {maCH} không tồn tại trong CauHoi.xml.");
                        continue;
                    }
                    if (maMH_CauHoi != maMH_De)
                    {
                        errors.Add($"Đề thi {maDT} (môn {maMH_De}) chứa câu hỏi {maCH} thuộc môn {maMH_CauHoi} (không cùng môn).");
                    }
                }
            }
            return errors;
        }
    }
}